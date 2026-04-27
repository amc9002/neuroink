using NeuroInk.Shared; // Тут павінен быць твой LetterData, StrokeData, PointData

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using NeuroInk.Shared.Models;

namespace NeuroInk
{
    public partial class MainWindow : Window
    {
        // 1. Дадзеныя для каліброўкі
        private readonly string[] _alphabet = "абвгдзеёжзійклмнопрстуўфхцчшыьэюя".Select(c => c.ToString()).ToArray();
        private int _currentLetterIndex = 0;
        private bool _isCalibrationMode = false;

        // 2. Сеткавы кліент (адзін на ўсё акно)
        private readonly HttpClient _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5000/") };

        public MainWindow()
        {
            InitializeComponent();
        }

        #region Кнопкі рэжымаў

        private void OnCalibrationClick(object sender, RoutedEventArgs e)
        {
            _isCalibrationMode = true;
            _currentLetterIndex = 0;
            BtnFinishCalibration.Visibility = Visibility.Visible; // Паказваем кнопку "Скончыць"
            UpdateCalibrationUI();
        }

        private void OnTestClick(object sender, RoutedEventArgs e)
        {
            ExitCalibrationMode();
            InstructionLabel.Text = "Рэжым тэставання: пішыце вольна";
            StatusLabel.Text = "Рэжым: Тэст";
        }

        private void OnFinishCalibrationClick(object sender, RoutedEventArgs e)
        {
            ExitCalibrationMode();
        }

        private void ExitCalibrationMode()
        {
            _isCalibrationMode = false;
            BtnFinishCalibration.Visibility = Visibility.Collapsed;
            InstructionLabel.Text = "Абярыце рэжым працы";
            StatusLabel.Text = "Рэжым: Чаканне";
            MyInkCanvas.Strokes.Clear();
        }

        #endregion

        #region Лагічныя метады

        private void UpdateCalibrationUI()
        {
            InstructionLabel.Text = $"Напішыце літару: {_alphabet[_currentLetterIndex]}";
            StatusLabel.Text = $"Юстыроўка: {_currentLetterIndex + 1}/{_alphabet.Length}";
            MyInkCanvas.Strokes.Clear();
        }

        private void OnClearClick(object sender, RoutedEventArgs e)
        {
            MyInkCanvas.Strokes.Clear();
        }

        private async void OnConfirmClick(object sender, RoutedEventArgs e)
        {
            if (MyInkCanvas.Strokes.Count == 0) return;

            // Апрацоўка інтэрфейсу: адключаем кнопку на час адпраўкі
            BtnConfirm.IsEnabled = false;

            try
            {
                // Збіраем усе штрыхі з палатна ў адну літару
                var letterData = CollectDataFromCanvas();

                // Адпраўляем на сервер
                var response = await _httpClient.PostAsJsonAsync("api/ink/save-reference", letterData);

                if (response.IsSuccessStatusCode)
                {
                    HandleSuccessfulSave();
                }
                else
                {
                    MessageBox.Show("Сервер не прыняў дадзеныя.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Памылка сувязі: {ex.Message}");
            }
            finally
            {
                BtnConfirm.IsEnabled = true;
            }
        }

        private LetterData CollectDataFromCanvas()
        {
            var letter = new LetterData
            {
                Symbol = _isCalibrationMode ? _alphabet[_currentLetterIndex] : "test"
            };

            foreach (var stroke in MyInkCanvas.Strokes)
            {
                var strokeData = new StrokeData();
                foreach (var point in stroke.StylusPoints)
                {
                    strokeData.Points.Add(new PointData
                    {
                        X = point.X,
                        Y = point.Y,
                        Pressure = (float)point.PressureFactor
                    });
                }
                letter.Strokes.Add(strokeData);
            }
            return letter;
        }

        private void HandleSuccessfulSave()
        {
            if (_isCalibrationMode)
            {
                // Калі ёсць куды ісці — ідзем да наступнай літары
                if (_currentLetterIndex < _alphabet.Length - 1)
                {
                    _currentLetterIndex++;
                    UpdateCalibrationUI();
                }
                else
                {
                    MessageBox.Show("Выдатна! Вы завяршылі ўвесь алфавіт.");
                    ExitCalibrationMode();
                }
            }
            else
            {
                MyInkCanvas.Strokes.Clear();
                StatusLabel.Text = "Тэст адпраўлены";
            }
        }

        #endregion
    }
}
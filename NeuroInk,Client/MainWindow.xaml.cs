using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using NeuroInk.Shared.Models;

namespace NeuroInk
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private async void MyInkCanvas_StrokeCollected(object sender, InkCanvasStrokeCollectedEventArgs e)
        {
            var currentStroke = new StrokeData();
            foreach (var point in e.Stroke.StylusPoints)
            {
                currentStroke.Points.Add(new PointData { X = point.X, Y = point.Y, Pressure = point.PressureFactor });
            }

            // Ствараем экзэмпляр і адпраўляем
            var senderService = new InkSender();
            await senderService.SendStrokeAsync(currentStroke);

            System.Diagnostics.Debug.WriteLine($"Захавана штрых з {currentStroke.Points.Count} пунктаў");
        }
    }
}
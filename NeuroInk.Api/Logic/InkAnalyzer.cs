using NeuroInk.Shared.Models;

namespace NeuroInk.Api.Logic
{
    public class InkAnalyzer
    {
        public double CalculateLength(StrokeData stroke)
        {
            double length = 0;
            for (int i = 0; i < stroke.Points.Count - 1; i++)
            {
                var p1 = stroke.Points[i];
                var p2 = stroke.Points[i + 1];
                double dx = p2.X - p1.X;
                double dy = p2.Y - p1.Y;
                length += Math.Sqrt(dx * dx + dy * dy);
            }
            return length;
        }

        public double CalculateDensity(StrokeData stroke, double length)
        {
            if (length == 0) return 0;
            return stroke.Points.Count / length;
        }

        public LetterData NormalizeLetter(LetterData letter, double targetSize = 100.0)
        {
            // 1. Знаходзім агульныя min/max сярод УСІХ кропак УСІХ штрыхоў
            var allPoints = letter.Strokes.SelectMany(s => s.Points).ToList();
            if (allPoints.Count == 0) return letter;

            double minX = allPoints.Min(p => p.X);
            double maxX = allPoints.Max(p => p.X);
            double minY = allPoints.Min(p => p.Y);
            double maxY = allPoints.Max(p => p.Y);

            double width = maxX - minX;
            double height = maxY - minY;

            // Выкарыстоўваем каэфіцыент, каб захаваць прапорцыі (Aspect Ratio)
            double scale = targetSize / Math.Max(width, height);

            var normalizedLetter = new LetterData();
            foreach (var stroke in letter.Strokes)
            {
                var newStroke = new StrokeData { Points = new List<PointData>() };
                foreach (var p in stroke.Points)
                {
                    newStroke.Points.Add(new PointData
                    {
                        X = (p.X - minX) * scale,
                        Y = (p.Y - minY) * scale,
                        Pressure = p.Pressure
                    });
                }
                normalizedLetter.Strokes.Add(newStroke);
            }
            return normalizedLetter;
        }
    }
}

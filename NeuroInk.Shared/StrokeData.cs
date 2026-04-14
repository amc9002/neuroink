namespace NeuroInk.Shared.Models
{
    public class PointData
    {
        public double X { get; set; }
        public double Y { get; set; }
        public float Pressure { get; set; }
    }

    public class StrokeData
    {
        public List<PointData> Points { get; set; } = new List<PointData>();
    }
}

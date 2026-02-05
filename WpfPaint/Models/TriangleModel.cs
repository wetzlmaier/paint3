using System.Windows.Media;

namespace WpfPaint.Models
{
    public class TriangleModel : ShapeModel
    {
        public PointCollection Points { get; set; } = new PointCollection();
        public bool IsRightTriangle { get; set; }
    }
}

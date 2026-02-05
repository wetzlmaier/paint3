using System.Windows.Media;

namespace WpfPaint.Models
{
    public class PolygonModel : ShapeModel
    {
        public PointCollection Points { get; set; } = new PointCollection();
    }
}

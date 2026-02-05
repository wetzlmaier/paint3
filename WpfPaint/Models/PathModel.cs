using System.Windows.Media;

namespace WpfPaint.Models
{
    public class PathModel : ShapeModel
    {
        public PointCollection Points { get; set; } = new PointCollection();
    }
}

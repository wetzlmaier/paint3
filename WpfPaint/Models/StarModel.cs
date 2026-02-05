using System.Windows.Media;

namespace WpfPaint.Models
{
    public class StarModel : ShapeModel
    {
        public PointCollection Points { get; set; } = new PointCollection();
        public int NumPoints { get; set; }
    }
}

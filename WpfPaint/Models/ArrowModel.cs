using System.Windows.Media;

namespace WpfPaint.Models
{
    public enum ArrowDirection { Left, Right, Up, Down }

    public class ArrowModel : ShapeModel
    {
        public PointCollection Points { get; set; } = new PointCollection();
        public ArrowDirection Direction { get; set; }
    }
}

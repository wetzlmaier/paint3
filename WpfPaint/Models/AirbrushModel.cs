using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace WpfPaint.Models
{
    public class AirbrushModel : ShapeModel
    {
        // We will store all the dots as points.
        public List<Point> Dots { get; set; } = new List<Point>();
    }
}

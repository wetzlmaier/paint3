using System.Windows.Media;

namespace WpfPaint.Models
{
    public class TextModel : ShapeModel
    {
        public string Text { get; set; } = string.Empty;
        public string FontFamily { get; set; } = "Arial";
        public double FontSize { get; set; } = 12;
        public bool IsBold { get; set; }
        public bool IsItalic { get; set; }
        public bool IsUnderline { get; set; }
        public bool IsStrikeout { get; set; }
    }
}

using System.Windows.Media.Imaging;

namespace WpfPaint.Models
{
    public class ImageModel : ShapeModel
    {
        public BitmapSource? ImageSource { get; set; }
    }
}

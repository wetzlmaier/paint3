using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;

namespace WpfPaint.Helpers
{
    public interface ICanvasService
    {
        void SaveCanvas(Visual visual, int width, int height, string filePath);
    }

    public class CanvasService : ICanvasService
    {
        public void SaveCanvas(Visual visual, int width, int height, string filePath)
        {
            RenderTargetBitmap rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(visual);

            BitmapEncoder encoder = new PngBitmapEncoder();
            string ext = Path.GetExtension(filePath).ToLower();
            encoder = ext switch
            {
                ".jpg" or ".jpeg" => new JpegBitmapEncoder(),
                ".bmp" => new BmpBitmapEncoder(),
                _ => new PngBitmapEncoder(),
            };

            encoder.Frames.Add(BitmapFrame.Create(rtb));
            using (var stream = File.Create(filePath))
            {
                encoder.Save(stream);
            }
        }
    }
}

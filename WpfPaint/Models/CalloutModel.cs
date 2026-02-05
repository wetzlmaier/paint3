using System.Windows.Media.Imaging;

namespace WpfPaint.Models
{
    public enum CalloutType { Cloud, RoundedRect, Oval }

    public class CalloutModel : ImageModel
    {
        public CalloutType Type { get; set; }
    }
}

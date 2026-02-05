using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

namespace WpfPaint.Models
{
    public abstract class ShapeModel : INotifyPropertyChanged
    {
        private double _x;
        public double X { get => _x; set => SetProperty(ref _x, value); }

        private double _y;
        public double Y { get => _y; set => SetProperty(ref _y, value); }

        private double _width;
        public double Width { get => _width; set => SetProperty(ref _width, value); }

        private double _height;
        public double Height { get => _height; set => SetProperty(ref _height, value); }

        private Color _strokeColor = Colors.Black;
        public Color StrokeColor { get => _strokeColor; set => SetProperty(ref _strokeColor, value); }

        private double _strokeThickness = 1.0;
        public double StrokeThickness { get => _strokeThickness; set => SetProperty(ref _strokeThickness, value); }

        private Color _fillColor = Colors.Transparent;
        public Color FillColor { get => _fillColor; set => SetProperty(ref _fillColor, value); }

        private bool _isSelected;
        public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value); }

        private double _rotation;
        public double Rotation { get => _rotation; set => SetProperty(ref _rotation, value); }

        private bool _flipHorizontal;
        public bool FlipHorizontal { get => _flipHorizontal; set => SetProperty(ref _flipHorizontal, value); }

        private bool _flipVertical;
        public bool FlipVertical { get => _flipVertical; set => SetProperty(ref _flipVertical, value); }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(storage, value)) return false;
            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WpfPaint.Models;

namespace WpfPaint.ViewModels
{
    public enum DrawingTool
    {
        Pencil, Eraser, Airbrush, Fill, Picker, Text,
        Line, Rectangle, Ellipse, RightTriangle, Triangle, Polygon, Diamond, Pentagon, Hexagon,
        RightArrow, LeftArrow, UpArrow, DownArrow,
        FourPointStar, FivePointStar, SixPointStar,
        CloudCallout, RoundedRectCallout, OvalCallout, Heart, Lightning,
        Image, Select
    }

    public class MainViewModel : ViewModelBase
    {
        public Func<Visual>? GetCanvasVisual { get; set; }
        private Helpers.ICanvasService _canvasService = new Helpers.CanvasService();

        private DrawingTool _currentTool = DrawingTool.Pencil;
        private Color _foregroundColor = Colors.Black;
        private Color _backgroundColor = Colors.White;
        private double _brushSize = 2.0;
        private string _text = "Sample Text";
        private string _fontFamily = "Arial";
        private double _fontSize = 12;
        private bool _isBold;
        private bool _isItalic;
        private ObservableCollection<ShapeModel> _shapes = new ObservableCollection<ShapeModel>();
        private ShapeModel? _selectedShape;
        private double _canvasWidth = 800;
        private double _canvasHeight = 600;

        public DrawingTool CurrentTool
        {
            get => _currentTool;
            set => SetProperty(ref _currentTool, value);
        }

        public Color ForegroundColor
        {
            get => _foregroundColor;
            set => SetProperty(ref _foregroundColor, value);
        }

        public Color BackgroundColor
        {
            get => _backgroundColor;
            set => SetProperty(ref _backgroundColor, value);
        }

        public double BrushSize
        {
            get => _brushSize;
            set => SetProperty(ref _brushSize, value);
        }

        public string Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }

        public string FontFamily
        {
            get => _fontFamily;
            set => SetProperty(ref _fontFamily, value);
        }

        public double FontSize
        {
            get => _fontSize;
            set => SetProperty(ref _fontSize, value);
        }

        public bool IsBold
        {
            get => _isBold;
            set => SetProperty(ref _isBold, value);
        }

        public bool IsItalic
        {
            get => _isItalic;
            set => SetProperty(ref _isItalic, value);
        }

        public ObservableCollection<ShapeModel> Shapes
        {
            get => _shapes;
            set => SetProperty(ref _shapes, value);
        }

        public ShapeModel? SelectedShape
        {
            get => _selectedShape;
            set => SetProperty(ref _selectedShape, value);
        }

        public double CanvasWidth
        {
            get => _canvasWidth;
            set => SetProperty(ref _canvasWidth, value);
        }

        public double CanvasHeight
        {
            get => _canvasHeight;
            set => SetProperty(ref _canvasHeight, value);
        }

        public ICommand SelectToolCommand { get; }
        public ICommand SelectColorCommand { get; }

        private ShapeModel? _activeShape;
        private Point _startPoint;
        private Random _random = new Random();

        private Stack<List<ShapeModel>> _undoStack = new Stack<List<ShapeModel>>();
        private Stack<List<ShapeModel>> _redoStack = new Stack<List<ShapeModel>>();

        public ICommand UndoCommand { get; }
        public ICommand RedoCommand { get; }
        public ICommand RotateLeftCommand { get; }
        public ICommand RotateRightCommand { get; }
        public ICommand FlipHorizontalCommand { get; }
        public ICommand FlipVerticalCommand { get; }
        public ICommand NewCommand { get; }
        public ICommand OpenCommand { get; }
        public ICommand SaveCommand { get; }

        public ICommand MouseDownCommand { get; }
        public ICommand MouseMoveCommand { get; }
        public ICommand MouseUpCommand { get; }

        public MainViewModel()
        {
            UndoCommand = new RelayCommand(_ => Undo(), _ => _undoStack.Count > 0);
            RedoCommand = new RelayCommand(_ => Redo(), _ => _redoStack.Count > 0);

            RotateLeftCommand = new RelayCommand(_ => Rotate(-90));
            RotateRightCommand = new RelayCommand(_ => Rotate(90));
            FlipHorizontalCommand = new RelayCommand(_ => Flip(true));
            FlipVerticalCommand = new RelayCommand(_ => Flip(false));
            NewCommand = new RelayCommand(_ => NewFile());
            OpenCommand = new RelayCommand(_ => OpenFile());
            SaveCommand = new RelayCommand(_ => SaveFile());

            MouseDownCommand = new RelayCommand(p => { if (p is Point pos) OnMouseDown(pos); });
            MouseMoveCommand = new RelayCommand(p => { if (p is Point pos) OnMouseMove(pos); });
            MouseUpCommand = new RelayCommand(p => { if (p is Point pos) OnMouseUp(pos); });

            SelectToolCommand = new RelayCommand(p => {
                if (p is DrawingTool tool) CurrentTool = tool;
                else if (p is string toolName && Enum.TryParse(toolName, out DrawingTool t)) CurrentTool = t;
            });

            SelectColorCommand = new RelayCommand(p => {
                if (p is Color color) ForegroundColor = color;
                else if (p is string colorName) ForegroundColor = (Color)ColorConverter.ConvertFromString(colorName);
            });
        }

        private void SaveState()
        {
            _undoStack.Push(Shapes.ToList());
            _redoStack.Clear();
        }

        private void Undo()
        {
            if (_undoStack.Count > 0)
            {
                _redoStack.Push(Shapes.ToList());
                Shapes = new ObservableCollection<ShapeModel>(_undoStack.Pop());
            }
        }

        private void Redo()
        {
            if (_redoStack.Count > 0)
            {
                _undoStack.Push(Shapes.ToList());
                Shapes = new ObservableCollection<ShapeModel>(_redoStack.Pop());
            }
        }

        private void Rotate(double angle)
        {
            if (SelectedShape != null)
            {
                SaveState();
                SelectedShape.Rotation += angle;
                OnPropertyChanged(nameof(Shapes));
            }
        }

        private void Flip(bool horizontal)
        {
            if (SelectedShape != null)
            {
                SaveState();
                if (horizontal) SelectedShape.FlipHorizontal = !SelectedShape.FlipHorizontal;
                else SelectedShape.FlipVertical = !SelectedShape.FlipVertical;
                OnPropertyChanged(nameof(Shapes));
            }
        }

        public void OnMouseDown(Point position)
        {
            _startPoint = position;

            if (CurrentTool == DrawingTool.Select)
            {
                SelectedShape = Shapes.LastOrDefault(s =>
                    position.X >= s.X && position.X <= s.X + s.Width &&
                    position.Y >= s.Y && position.Y <= s.Y + s.Height);
                return;
            }

            if (CurrentTool == DrawingTool.Picker)
            {
                PickColor(position);
                return;
            }

            SaveState();

            switch (CurrentTool)
            {
                case DrawingTool.Pencil:
                case DrawingTool.Eraser:
                    var path = new PathModel
                    {
                        StrokeColor = CurrentTool == DrawingTool.Eraser ? BackgroundColor : ForegroundColor,
                        StrokeThickness = BrushSize
                    };
                    path.Points.Add(position);
                    _activeShape = path;
                    Shapes.Add(path);
                    break;
                case DrawingTool.Line:
                    _activeShape = new LineModel { StartPoint = position, EndPoint = position, StrokeColor = ForegroundColor, StrokeThickness = BrushSize };
                    Shapes.Add(_activeShape);
                    break;
                case DrawingTool.Rectangle:
                    _activeShape = new RectangleModel { X = position.X, Y = position.Y, Width = 0, Height = 0, StrokeColor = ForegroundColor, StrokeThickness = BrushSize };
                    Shapes.Add(_activeShape);
                    break;
                case DrawingTool.Ellipse:
                    _activeShape = new EllipseModel { X = position.X, Y = position.Y, Width = 0, Height = 0, StrokeColor = ForegroundColor, StrokeThickness = BrushSize };
                    Shapes.Add(_activeShape);
                    break;
                case DrawingTool.Text:
                    _activeShape = new TextModel
                    {
                        X = position.X,
                        Y = position.Y,
                        Text = Text,
                        FontFamily = FontFamily,
                        FontSize = FontSize,
                        IsBold = IsBold,
                        IsItalic = IsItalic,
                        StrokeColor = ForegroundColor
                    };
                    Shapes.Add(_activeShape);
                    break;
                case DrawingTool.Triangle:
                    _activeShape = new TriangleModel { X = position.X, Y = position.Y, Width = 0, Height = 0, StrokeColor = ForegroundColor, StrokeThickness = BrushSize, IsRightTriangle = false };
                    Shapes.Add(_activeShape);
                    break;
                case DrawingTool.RightTriangle:
                    _activeShape = new TriangleModel { X = position.X, Y = position.Y, Width = 0, Height = 0, StrokeColor = ForegroundColor, StrokeThickness = BrushSize, IsRightTriangle = true };
                    Shapes.Add(_activeShape);
                    break;
                case DrawingTool.Diamond:
                case DrawingTool.Pentagon:
                case DrawingTool.Hexagon:
                case DrawingTool.RightArrow:
                case DrawingTool.LeftArrow:
                case DrawingTool.UpArrow:
                case DrawingTool.DownArrow:
                case DrawingTool.FourPointStar:
                case DrawingTool.FivePointStar:
                case DrawingTool.SixPointStar:
                    var polyShape = new PolygonModel { X = position.X, Y = position.Y, Width = 0, Height = 0, StrokeColor = ForegroundColor, StrokeThickness = BrushSize, FillColor = BackgroundColor };
                    _activeShape = polyShape;
                    Shapes.Add(_activeShape);
                    break;
                case DrawingTool.Airbrush:
                    var airbrush = new AirbrushModel { StrokeColor = ForegroundColor, StrokeThickness = BrushSize * 2 };
                    _activeShape = airbrush;
                    Shapes.Add(airbrush);
                    AddAirbrushPoints(airbrush, position);
                    break;
                case DrawingTool.Heart:
                case DrawingTool.Lightning:
                case DrawingTool.CloudCallout:
                case DrawingTool.RoundedRectCallout:
                case DrawingTool.OvalCallout:
                    _activeShape = CreateImageShape(CurrentTool, position);
                    Shapes.Add(_activeShape);
                    break;
                case DrawingTool.Polygon:
                    if (_activeShape is PolygonModel poly)
                    {
                        poly.Points.Add(position);
                    }
                    else
                    {
                        var newPoly = new PolygonModel { StrokeColor = ForegroundColor, StrokeThickness = BrushSize, FillColor = BackgroundColor };
                        newPoly.Points.Add(position);
                        newPoly.Points.Add(position);
                        _activeShape = newPoly;
                        Shapes.Add(newPoly);
                    }
                    break;
                // Add more shapes later...
            }
        }

        private ImageModel CreateImageShape(DrawingTool tool, Point position)
        {
            string fileName = tool switch
            {
                DrawingTool.Heart => "Heart.png",
                DrawingTool.Lightning => "Lightning.png",
                DrawingTool.CloudCallout => "Cloud callout.png",
                DrawingTool.RoundedRectCallout => "Rounded rectangular callout.png",
                DrawingTool.OvalCallout => "Oval callout.png",
                _ => ""
            };

            var bitmap = new BitmapImage(new Uri($"pack://application:,,,/Resources/{fileName}"));
            return new ImageModel { ImageSource = bitmap, X = position.X, Y = position.Y, Width = 0, Height = 0 };
        }

        private void AddAirbrushPoints(AirbrushModel airbrush, Point position)
        {
            int count = (int)(BrushSize * 5);
            double radius = BrushSize * 5;
            for (int i = 0; i < count; i++)
            {
                double angle = _random.NextDouble() * 2 * Math.PI;
                double dist = _random.NextDouble() * radius;
                double x = position.X + Math.Cos(angle) * dist;
                double y = position.Y + Math.Sin(angle) * dist;
                airbrush.Dots.Add(new Point(x, y));
            }
        }

        public void OnMouseMove(Point position)
        {
            if (_activeShape == null) return;

            double x = Math.Min(_startPoint.X, position.X);
            double y = Math.Min(_startPoint.Y, position.Y);
            double w = Math.Abs(_startPoint.X - position.X);
            double h = Math.Abs(_startPoint.Y - position.Y);

            if (_activeShape is PathModel path)
            {
                path.Points.Add(position);
                // Trigger property change for rendering
                OnPropertyChanged(nameof(Shapes));
            }
            else if (_activeShape is AirbrushModel airbrush)
            {
                AddAirbrushPoints(airbrush, position);
                OnPropertyChanged(nameof(Shapes));
            }
            else if (_activeShape is LineModel line)
            {
                line.EndPoint = position;
                OnPropertyChanged(nameof(Shapes));
            }
            else if (_activeShape is PolygonModel poly && CurrentTool != DrawingTool.Polygon)
            {
                _activeShape.X = x;
                _activeShape.Y = y;
                _activeShape.Width = w;
                _activeShape.Height = h;
                UpdateSpecializedPolygon(poly, CurrentTool, w, h);
                OnPropertyChanged(nameof(Shapes));
            }
            else if (_activeShape is PolygonModel poly2 && CurrentTool == DrawingTool.Polygon)
            {
                poly2.Points[poly2.Points.Count - 1] = position;
                OnPropertyChanged(nameof(Shapes));
            }
            else if (_activeShape is TriangleModel tri)
            {
                tri.X = x;
                tri.Y = y;
                tri.Width = w;
                tri.Height = h;
                UpdateTrianglePoints(tri, w, h);
                OnPropertyChanged(nameof(Shapes));
            }
            else if (_activeShape != null)
            {
                _activeShape.X = x;
                _activeShape.Y = y;
                _activeShape.Width = w;
                _activeShape.Height = h;
                OnPropertyChanged(nameof(Shapes));
            }
        }

        private void UpdateTrianglePoints(TriangleModel tri, double w, double h)
        {
            tri.Points.Clear();
            if (tri.IsRightTriangle)
            {
                tri.Points.Add(new Point(0, 0));
                tri.Points.Add(new Point(w, h));
                tri.Points.Add(new Point(0, h));
            }
            else
            {
                tri.Points.Add(new Point(w / 2, 0));
                tri.Points.Add(new Point(w, h));
                tri.Points.Add(new Point(0, h));
            }
        }

        private void UpdateSpecializedPolygon(PolygonModel poly, DrawingTool tool, double w, double h)
        {
            poly.Points.Clear();
            switch (tool)
            {
                case DrawingTool.Diamond:
                    poly.Points.Add(new Point(w / 2, 0));
                    poly.Points.Add(new Point(w, h / 2));
                    poly.Points.Add(new Point(w / 2, h));
                    poly.Points.Add(new Point(0, h / 2));
                    break;
                case DrawingTool.Pentagon:
                    poly.Points.Add(new Point(w * 0.5, 0));
                    poly.Points.Add(new Point(w, h * 0.38));
                    poly.Points.Add(new Point(w * 0.81, h));
                    poly.Points.Add(new Point(w * 0.19, h));
                    poly.Points.Add(new Point(0, h * 0.38));
                    break;
                case DrawingTool.Hexagon:
                    poly.Points.Add(new Point(w * 0.5, 0));
                    poly.Points.Add(new Point(w, h * 0.25));
                    poly.Points.Add(new Point(w, h * 0.75));
                    poly.Points.Add(new Point(w * 0.5, h));
                    poly.Points.Add(new Point(0, h * 0.75));
                    poly.Points.Add(new Point(0, h * 0.25));
                    break;
                case DrawingTool.RightArrow:
                    poly.Points.Add(new Point(w * 0.5, 0));
                    poly.Points.Add(new Point(w, h * 0.5));
                    poly.Points.Add(new Point(w * 0.5, h));
                    poly.Points.Add(new Point(w * 0.5, h * 0.75));
                    poly.Points.Add(new Point(0, h * 0.75));
                    poly.Points.Add(new Point(0, h * 0.25));
                    poly.Points.Add(new Point(w * 0.5, h * 0.25));
                    break;
                case DrawingTool.LeftArrow:
                    poly.Points.Add(new Point(w * 0.5, 0));
                    poly.Points.Add(new Point(0, h * 0.5));
                    poly.Points.Add(new Point(w * 0.5, h));
                    poly.Points.Add(new Point(w * 0.5, h * 0.75));
                    poly.Points.Add(new Point(w, h * 0.75));
                    poly.Points.Add(new Point(w, h * 0.25));
                    poly.Points.Add(new Point(w * 0.5, h * 0.25));
                    break;
                case DrawingTool.UpArrow:
                    poly.Points.Add(new Point(w * 0.5, 0));
                    poly.Points.Add(new Point(w, h * 0.5));
                    poly.Points.Add(new Point(w * 0.75, h * 0.5));
                    poly.Points.Add(new Point(w * 0.75, h));
                    poly.Points.Add(new Point(w * 0.25, h));
                    poly.Points.Add(new Point(w * 0.25, h * 0.5));
                    poly.Points.Add(new Point(0, h * 0.5));
                    break;
                case DrawingTool.DownArrow:
                    poly.Points.Add(new Point(w * 0.5, h));
                    poly.Points.Add(new Point(w, h * 0.5));
                    poly.Points.Add(new Point(w * 0.75, h * 0.5));
                    poly.Points.Add(new Point(w * 0.75, 0));
                    poly.Points.Add(new Point(w * 0.25, 0));
                    poly.Points.Add(new Point(w * 0.25, h * 0.5));
                    poly.Points.Add(new Point(0, h * 0.5));
                    break;
                case DrawingTool.FourPointStar:
                    poly.Points.Add(new Point(w * 0.5, 0));
                    poly.Points.Add(new Point(w * 0.62, h * 0.38));
                    poly.Points.Add(new Point(w, h * 0.5));
                    poly.Points.Add(new Point(w * 0.62, h * 0.62));
                    poly.Points.Add(new Point(w * 0.5, h));
                    poly.Points.Add(new Point(w * 0.38, h * 0.62));
                    poly.Points.Add(new Point(0, h * 0.5));
                    poly.Points.Add(new Point(w * 0.38, h * 0.38));
                    break;
                case DrawingTool.FivePointStar:
                    poly.Points.Add(new Point(w * 0.5, 0));
                    poly.Points.Add(new Point(w * 0.62, h * 0.38));
                    poly.Points.Add(new Point(w, h * 0.39));
                    poly.Points.Add(new Point(w * 0.7, h * 0.62));
                    poly.Points.Add(new Point(w * 0.81, h));
                    poly.Points.Add(new Point(w * 0.5, h * 0.78));
                    poly.Points.Add(new Point(w * 0.19, h));
                    poly.Points.Add(new Point(w * 0.3, h * 0.62));
                    poly.Points.Add(new Point(0, h * 0.39));
                    poly.Points.Add(new Point(w * 0.38, h * 0.38));
                    break;
                case DrawingTool.SixPointStar:
                    poly.Points.Add(new Point(w * 0.5, 0));
                    poly.Points.Add(new Point(w * 0.68, h * 0.25));
                    poly.Points.Add(new Point(w, h * 0.25));
                    poly.Points.Add(new Point(w * 0.84, h * 0.5));
                    poly.Points.Add(new Point(w, h * 0.75));
                    poly.Points.Add(new Point(w * 0.68, h * 0.75));
                    poly.Points.Add(new Point(w * 0.5, h));
                    poly.Points.Add(new Point(w * 0.32, h * 0.75));
                    poly.Points.Add(new Point(0, h * 0.75));
                    poly.Points.Add(new Point(w * 0.16, h * 0.5));
                    poly.Points.Add(new Point(0, h * 0.25));
                    poly.Points.Add(new Point(w * 0.32, h * 0.25));
                    break;
            }
        }

        private void PickColor(Point position)
        {
            var visual = GetCanvasVisual?.Invoke();
            if (visual == null) return;

            try
            {
                RenderTargetBitmap rtb = new RenderTargetBitmap(1, 1, 96, 96, PixelFormats.Pbgra32);
                DrawingVisual dv = new DrawingVisual();
                using (DrawingContext dc = dv.RenderOpen())
                {
                    VisualBrush vb = new VisualBrush(visual)
                    {
                        Viewbox = new Rect(position.X, position.Y, 1, 1),
                        ViewboxUnits = BrushMappingMode.Absolute
                    };
                    dc.DrawRectangle(vb, null, new Rect(0, 0, 1, 1));
                }
                rtb.Render(dv);
                byte[] pixels = new byte[4];
                rtb.CopyPixels(pixels, 4, 0);
                ForegroundColor = Color.FromArgb(pixels[3], pixels[2], pixels[1], pixels[0]);
            }
            catch { }
        }

        public void OnMouseUp(Point position)
        {
            if (CurrentTool == DrawingTool.Polygon && _activeShape is PolygonModel poly)
            {
                if (poly.Points.Count > 2)
                {
                    Point first = poly.Points[0];
                    if (Math.Abs(position.X - first.X) < 10 && Math.Abs(position.Y - first.Y) < 10)
                    {
                        // Close polygon
                        poly.Points.RemoveAt(poly.Points.Count - 1); // remove the moving point
                        _activeShape = null;
                        return;
                    }
                }
            }

            if (CurrentTool != DrawingTool.Polygon)
            {
                _activeShape = null;
            }
        }

        private void NewFile()
        {
            if (MessageBox.Show("Are you sure?", "New", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {
                Shapes.Clear();
                _undoStack.Clear();
                _redoStack.Clear();
            }
        }

        private void OpenFile()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp"
            };

            if (dialog.ShowDialog() == true)
            {
                Shapes.Clear();
                var bitmap = new BitmapImage(new Uri(dialog.FileName));
                CanvasWidth = bitmap.PixelWidth;
                CanvasHeight = bitmap.PixelHeight;
                Shapes.Add(new ImageModel { ImageSource = bitmap, Width = CanvasWidth, Height = CanvasHeight });
                SaveState();
            }
        }

        private void SaveFile()
        {
            var visual = GetCanvasVisual?.Invoke();
            if (visual == null) return;

            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp"
            };

            if (dialog.ShowDialog() == true)
            {
                _canvasService.SaveCanvas(visual, (int)CanvasWidth, (int)CanvasHeight, dialog.FileName);
            }
        }
    }
}

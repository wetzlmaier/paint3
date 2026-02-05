using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfPaint.Helpers
{
    public static class MouseBehaviour
    {
        public static readonly DependencyProperty MouseDownCommandProperty =
            DependencyProperty.RegisterAttached("MouseDownCommand", typeof(ICommand), typeof(MouseBehaviour), new PropertyMetadata(null, OnMouseDownCommandChanged));

        public static readonly DependencyProperty MouseMoveCommandProperty =
            DependencyProperty.RegisterAttached("MouseMoveCommand", typeof(ICommand), typeof(MouseBehaviour), new PropertyMetadata(null, OnMouseMoveCommandChanged));

        public static readonly DependencyProperty MouseUpCommandProperty =
            DependencyProperty.RegisterAttached("MouseUpCommand", typeof(ICommand), typeof(MouseBehaviour), new PropertyMetadata(null, OnMouseUpCommandChanged));

        public static readonly DependencyProperty CanvasReferenceProperty =
            DependencyProperty.RegisterAttached("CanvasReference", typeof(ViewModels.MainViewModel), typeof(MouseBehaviour), new PropertyMetadata(null, OnCanvasReferenceChanged));

        public static void SetMouseDownCommand(DependencyObject target, ICommand value) => target.SetValue(MouseDownCommandProperty, value);
        public static void SetMouseMoveCommand(DependencyObject target, ICommand value) => target.SetValue(MouseMoveCommandProperty, value);
        public static void SetMouseUpCommand(DependencyObject target, ICommand value) => target.SetValue(MouseUpCommandProperty, value);
        public static void SetCanvasReference(DependencyObject target, ViewModels.MainViewModel value) => target.SetValue(CanvasReferenceProperty, value);

        private static void OnCanvasReferenceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Visual visual && e.NewValue is ViewModels.MainViewModel vm)
            {
                vm.GetCanvasVisual = () => visual;
            }
        }

        private static void OnMouseDownCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is UIElement element)
            {
                element.MouseDown += (sender, args) =>
                {
                    var command = (ICommand)element.GetValue(MouseDownCommandProperty);
                    var pos = args.GetPosition(element);
                    if (command?.CanExecute(pos) == true) command.Execute(pos);
                };
            }
        }

        private static void OnMouseMoveCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is UIElement element)
            {
                element.MouseMove += (sender, args) =>
                {
                    var command = (ICommand)element.GetValue(MouseMoveCommandProperty);
                    var pos = args.GetPosition(element);
                    if (command?.CanExecute(pos) == true) command.Execute(pos);
                };
            }
        }

        private static void OnMouseUpCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is UIElement element)
            {
                element.MouseUp += (sender, args) =>
                {
                    var command = (ICommand)element.GetValue(MouseUpCommandProperty);
                    var pos = args.GetPosition(element);
                    if (command?.CanExecute(pos) == true) command.Execute(pos);
                };
            }
        }
    }
}

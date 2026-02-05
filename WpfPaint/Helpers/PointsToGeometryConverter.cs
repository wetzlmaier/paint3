using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace WpfPaint.Helpers
{
    public class PointsToGeometryConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is List<Point> points)
            {
                GeometryGroup group = new GeometryGroup();
                foreach (var point in points)
                {
                    group.Children.Add(new EllipseGeometry(point, 1, 1));
                }
                return group;
            }
            return Geometry.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

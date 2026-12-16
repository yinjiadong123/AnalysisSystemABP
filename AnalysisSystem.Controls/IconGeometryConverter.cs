using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace AnalysisSystem.Controls;

internal sealed class IconGeometryConverter : IValueConverter
{
    public static readonly IconGeometryConverter Instance = new();
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string text || string.IsNullOrWhiteSpace(text)) return null;
        try { return Geometry.Parse(text); } catch (FormatException) { return null; }
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

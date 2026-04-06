using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Vcd.Hmi.Wpf.Views.Teach;

/// <summary>Maps bool active flag to a status cell brush; ConverterParameter "Red" or "Green" (default green).</summary>
public sealed class ActiveStatusBrushConverter : IValueConverter
{
  private static readonly SolidColorBrush Neutral = Create("#FF2D3748");
  private static readonly SolidColorBrush Green = Create("#FF22C55E");
  private static readonly SolidColorBrush Red = Create("#FFEF4444");

  public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
  {
    bool active = value is true;
    if (!active)
      return Neutral;
    string? mode = parameter?.ToString();
    return string.Equals(mode, "Red", StringComparison.OrdinalIgnoreCase) ? Red : Green;
  }

  public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
      throw new NotSupportedException();

  private static SolidColorBrush Create(string hex)
  {
    var b = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
    b.Freeze();
    return b;
  }
}

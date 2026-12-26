using System.Globalization;
using System.Windows.Data;

namespace AniTrack.Support;

/// <summary>
/// Calculates how many cards fit next to each other in a list of the given width.
/// </summary>
public class WidthToColumnsConverter : IValueConverter
{
    private const double MinCardWidth = 150;
    private const double ScrollBarSpace = 30;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        double width = (double)value - ScrollBarSpace;
        return Math.Max(1, (int)(width / MinCardWidth));
    }

    // The binding only goes from the width to the columns, never back.
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

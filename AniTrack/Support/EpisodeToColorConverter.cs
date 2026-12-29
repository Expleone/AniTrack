using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows;

namespace AniTrack.Support
{
    class EpisodeToColorConverter : IMultiValueConverter
    {
        private static readonly Brush NotWatchedBrush = CreateFrozenBrush(0xE0, 0xE0, 0xE0); // Light gray
        private static readonly Brush WatchedBrush = CreateFrozenBrush(0x4C, 0xAF, 0x50); // Green
        private static readonly Brush FillerBrush = CreateFrozenBrush(0xFF, 0x98, 0x00); // Orange
        private static readonly Brush RecapBrush = CreateFrozenBrush(0xBA, 0x68, 0xC8); // Purple
        private static readonly Brush SkippedBrush = CreateFrozenBrush(0x60, 0x7D, 0x8B); // Slate / muted blue-gray

        private static Brush CreateFrozenBrush(byte r, byte g, byte b)
        {
            var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 5 
                && values[0] is int episodeNumber 
                && values[1] is int watched
                && values[2] is HashSet<int> fillerEpisodes
                && values[3] is HashSet<int> recapEpisodes
                && values[4] is HashSet<int> skippedEpisodes)
            {
                if (skippedEpisodes.Contains(episodeNumber))
                {
                    return SkippedBrush;
                }
                if (episodeNumber <= watched)
                {
                    return WatchedBrush;
                }
                if (recapEpisodes.Contains(episodeNumber))
                {
                    return RecapBrush;
                }
                if (fillerEpisodes.Contains(episodeNumber))
                {
                    return FillerBrush;
                }
                
                return Application.Current.TryFindResource("ControlFillColorDefaultBrush") ?? NotWatchedBrush;
            }
            return Application.Current.TryFindResource("ControlFillColorDefaultBrush") ?? NotWatchedBrush;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}

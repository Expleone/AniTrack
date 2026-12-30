using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows;

namespace AniTrack.Support
{
    class EpisodeToTextConverter : IMultiValueConverter
    {

        
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 5 
                && values[0] is int episodeNumber 
                && values[1] is int watched
                && values[2] is HashSet<int> fillerEpisodes
                && values[3] is HashSet<int> recapEpisodes
                && values[4] is HashSet<int> skippedEpisodes)
            {
                string Text = string.Empty;
                if (skippedEpisodes.Contains(episodeNumber))
                {
                    Text = "Skipped";
                }else if (episodeNumber <= watched)
                {
                    Text = "Watched";
                }
                if (recapEpisodes.Contains(episodeNumber))
                {
                    if (!string.IsNullOrEmpty(Text))
                    {
                        Text += "\nRecap";
                    }
                    else
                    {
                        Text = "Recap";
                    }
                }
                if (fillerEpisodes.Contains(episodeNumber))
                {
                    if (!string.IsNullOrEmpty(Text))
                    {
                        Text += "\nFiller";
                    }
                    else
                    {
                        Text = "Filler";
                    }
                }
                if (!string.IsNullOrEmpty(Text))
                {
                    return Text;
                }
                return "Not Watched";
            }
            return "Unknown";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}

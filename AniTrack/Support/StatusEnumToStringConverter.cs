using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using AniTrack.Models;

namespace AniTrack.Support
{
    public class StatusEnumToStringConverter : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is WatchStatus status)
            {
                switch (status)
                {
                    case WatchStatus.Watching:
                        return "Watching";
                    case WatchStatus.Completed:
                        return "Completed";
                    case WatchStatus.OnHold:
                        return "On Hold";
                    case WatchStatus.Dropped:
                        return "Dropped";
                    case WatchStatus.PlanToWatch:
                        return "Plan to Watch";
                }
            }
            return string.Empty;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture){
            if (value is string statusString)
            {
                switch (statusString)
                {
                    case "Watching":
                        return WatchStatus.Watching;
                    case "Completed":
                        return WatchStatus.Completed;
                    case "On Hold":
                        return WatchStatus.OnHold;
                    case "Dropped":
                        return WatchStatus.Dropped;
                    case "Plan to Watch":
                        return WatchStatus.PlanToWatch;
                }
            }
            throw new NotSupportedException($"Cannot convert back from '{value}' to WatchStatus.");

        }
    }
}

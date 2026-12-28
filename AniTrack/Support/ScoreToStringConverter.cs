using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Data;

namespace AniTrack.Support
{
    public class ScoreToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is int score)
            {
                switch (score)
                {
                    case 0:
                        return "Not Rated";
                    case 1:
                        return "1 - Appalling";
                    case 2:
                        return "2 - Horrible";
                    case 3:
                        return "3 - Very Bad";
                    case 4:
                        return "4 - Bad";
                    case 5:
                        return "5 - Average";
                    case 6:
                        return "6 - Fine";
                    case 7:
                        return "7 - Good";
                    case 8:
                        return "8 - Very Good";
                    case 9:
                        return "9 - Great";
                    case 10:
                        return "10 - Masterpiece";
                }
            }
            return string.Empty;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is string scoreString)
            {
                switch (scoreString)
                {
                    case "Not Rated":
                        return 0;
                    case "1 - Appalling":
                        return 1;
                    case "2 - Horrible":
                        return 2;
                    case "3 - Very Bad":
                        return 3;
                    case "4 - Bad":
                        return 4;
                    case "5 - Average":
                        return 5;
                    case "6 - Fine":
                        return 6;
                    case "7 - Good":
                        return 7;
                    case "8 - Very Good":
                        return 8;
                    case "9 - Great":
                        return 9;
                    case "10 - Masterpiece":
                        return 10;
                }
            }
            return 0;
        }
    }
}

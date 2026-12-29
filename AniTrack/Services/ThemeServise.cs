using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
#pragma warning disable WPF0001
namespace AniTrack.Services
{
    public class ThemeServise : IThemeService
    {
        public void SetDark(bool isDark)
        {
            Application.Current.ThemeMode = isDark ? ThemeMode.Dark : ThemeMode.Light;
        }
    }
}

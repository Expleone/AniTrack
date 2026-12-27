using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace AniTrack.Controls
{
    public class EpisodeTracker : Control
    {
        static EpisodeTracker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(EpisodeTracker),
                new FrameworkPropertyMetadata(typeof(EpisodeTracker)));
        }

        // the number that comes from outside
        public static readonly DependencyProperty EpisodeCountProperty =
            DependencyProperty.Register(nameof(EpisodeCount), typeof(int), typeof(EpisodeTracker),
                new PropertyMetadata(0, OnEpisodeCountChanged));

        public int EpisodeCount
        {
            get => (int)GetValue(EpisodeCountProperty);
            set => SetValue(EpisodeCountProperty, value);
        }

        private static readonly DependencyPropertyKey EpisodeNumberKey =
            DependencyProperty.RegisterReadOnly(nameof(EpisodeNumbers), typeof(IEnumerable<int>),
                typeof(EpisodeTracker), new PropertyMetadata(null));
        public static readonly DependencyProperty EpisodeNumbersProperty = EpisodeNumberKey.DependencyProperty;
        public IEnumerable<int>? EpisodeNumbers => (IEnumerable<int>?)GetValue(EpisodeNumbersProperty);


        private static void OnEpisodeCountChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            int count = Math.Max(0, (int)e.NewValue);
            d.SetValue(EpisodeNumberKey, Enumerable.Range(1, count).ToList());
        }
    }
}

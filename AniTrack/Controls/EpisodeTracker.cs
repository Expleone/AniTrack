using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AniTrack.Controls
{
    public class EpisodeTracker : Control
    {
        static EpisodeTracker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(EpisodeTracker),
                new FrameworkPropertyMetadata(typeof(EpisodeTracker)));
        }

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

        public static readonly DependencyProperty WatchedProperty =
            DependencyProperty.Register(nameof(Watched), typeof(int), typeof(EpisodeTracker),
                new PropertyMetadata(0));

        public int Watched
        {
            get => (int)GetValue(WatchedProperty);
            set => SetValue(WatchedProperty, value);
        }

        public static readonly DependencyProperty EpisodeCommandProperty =
            DependencyProperty.Register(nameof(EpisodeCommand), typeof(ICommand), typeof(EpisodeTracker),
                new PropertyMetadata(null));

        public ICommand? EpisodeCommand
        {
            get => (ICommand?)GetValue(EpisodeCommandProperty);
            set => SetValue(EpisodeCommandProperty, value);
        }

        public static readonly DependencyProperty SkipEpisodeCommandProperty =
            DependencyProperty.Register(nameof(SkipEpisodeCommand), typeof(ICommand), typeof(EpisodeTracker),
                new PropertyMetadata(null));

        public ICommand? SkipEpisodeCommand
        {
            get => (ICommand?)GetValue(SkipEpisodeCommandProperty);
            set => SetValue(SkipEpisodeCommandProperty, value);
        }

        public static readonly DependencyProperty SkippedEpisodesProperty =
            DependencyProperty.Register(nameof(SkippedEpisodes), typeof(IReadOnlySet<int>), typeof(EpisodeTracker),
        new PropertyMetadata(null));

        public IReadOnlySet<int>? SkippedEpisodes
        {
            get => (IReadOnlySet<int>?)GetValue(SkippedEpisodesProperty);
            set => SetValue(SkippedEpisodesProperty, value);
        }

        public static readonly DependencyProperty FillerEpisodesProperty =
            DependencyProperty.Register(nameof(FillerEpisodes), typeof(IReadOnlySet<int>), typeof(EpisodeTracker),
                new PropertyMetadata(null));

        public IReadOnlySet<int>? FillerEpisodes
        {
            get => (IReadOnlySet<int>?)GetValue(FillerEpisodesProperty);
            set => SetValue(FillerEpisodesProperty, value);
        }

        public static readonly DependencyProperty RecapEpisodesProperty =
            DependencyProperty.Register(nameof(RecapEpisodes), typeof(IReadOnlySet<int>), typeof(EpisodeTracker),
                new PropertyMetadata(null));

        public IReadOnlySet<int>? RecapEpisodes
        {
            get => (IReadOnlySet<int>?)GetValue(RecapEpisodesProperty);
            set => SetValue(RecapEpisodesProperty, value);
        }
        private static void OnEpisodeCountChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            int count = Math.Max(0, (int)e.NewValue);
            d.SetValue(EpisodeNumberKey, Enumerable.Range(1, count).ToList());
        }
    }
}
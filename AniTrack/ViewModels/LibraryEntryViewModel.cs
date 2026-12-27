using AniTrack.Models;
using AniTrack.Support;

namespace AniTrack.ViewModels
{
    public class LibraryEntryViewModel : ViewModelBase
    {
        private readonly LibraryEntry _entry;
        private readonly Func<Task> _save;
        private readonly LibraryViewModel _library;
        public RelayCommand MarkNextCommand { get; }
        public RelayCommand MarkWatchedCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public LibraryEntryViewModel(LibraryEntry entry, Func<Task> save, LibraryViewModel library)
        {
            _entry = entry;
            _save = save;
            _library = library;
            MarkNextCommand = new RelayCommand(_ => MarkNext(), _ => CanMarkNext());
            DeleteCommand = new RelayCommand(_ => Delete());
            MarkWatchedCommand = new RelayCommand(param =>
            {
                if (param is int episodeNumber)
                {
                    MarkWatched(episodeNumber);
                }
            }, param => param is int episodeNumber && episodeNumber >= 0 && episodeNumber <= EpisodeCount);

            UpdatedThisSession = false;
        }

        public bool UpdatedThisSession { get; set; }
        public LibraryEntry Entry { get => _entry; }
        public AnimeModel Anime { get => _entry.Anime; }
        public WatchStatus Status
        {
            get => _entry.Status;
            set
            {
                if (_entry.Status != value)
                {
                    _entry.Status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }
        public int Score
        {
            get => _entry.Score;
            set
            {
                if (_entry.Score != value)
                {
                    _entry.Score = value;
                    OnPropertyChanged(nameof(Score));
                }
            }
        }
        public string? Notes
        {
            get => _entry.Notes;
            set
            {
                if (_entry.Notes != value)
                {
                    _entry.Notes = value;
                    OnPropertyChanged(nameof(Notes));
                }
            }
        }
        public DateTime? StartDate
        {
            get => _entry.StartDate;
            set
            {
                if (_entry.StartDate != value)
                {
                    _entry.StartDate = value;
                    OnPropertyChanged(nameof(StartDate));
                }
            }
        }
        public DateTime? EndDate
        {
            get => _entry.EndDate;
            set
            {
                if (_entry.EndDate != value)
                {
                    _entry.EndDate = value;
                    OnPropertyChanged(nameof(EndDate));
                }
            }
        }
        public DateTime? LastWatched
        {
            get => _entry.LastWatched;
            set
            {
                if (_entry.LastWatched != value)
                {
                    _entry.LastWatched = value;
                    OnPropertyChanged(nameof(LastWatched));
                }
            }
        }

        public string? ImageUrl
        {
            get => _entry.Anime.ImageUrl;
        }

        public int Watched
        {
            get => _entry.Watched;
            set
            {
                if (_entry.Watched != value)
                {
                    _entry.Watched = value;
                    OnPropertyChanged(nameof(Watched));
                    OnPropertyChanged(nameof(WatchedDisplay));
                    OnPropertyChanged(nameof(ProgressBarMax));
                }
            }
        }
        public string Title
        {
            get => _entry.Anime.Title ?? _entry.Anime.TitleEnglish ?? _entry.Anime.TitleJapanese ?? "Unknown Title";
        }


        public string WatchedDisplay => $"{Watched}/{Anime.Episodes?.ToString() ?? "?"}";

        public int ProgressBarMax => Anime.Episodes ?? (Watched * 2 == 0 ? 1 : Watched * 2);

        public bool CanMarkNext() => !(Watched >= _entry.Anime.Episodes);

        public void UpdateAnimeDetails(AnimeModel anime)
        {
            if (anime.MalId != _entry.Anime.MalId)
                throw new ArgumentException("Anime ID does not match the entry's anime ID.");
            _entry.UpdateAnime(anime);
            OnPropertyChanged(nameof(Anime));
            OnPropertyChanged(nameof(ImageUrl));
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(WatchedDisplay));
            OnPropertyChanged(nameof(ProgressBarMax));
            OnPropertyChanged(nameof(EpisodeCount));
        }

        public int EpisodeCount => Anime.Episodes ?? _entry.EpisodesInfo.LastEpisodeNumber ?? 0;

        public HashSet<int> FillerEpisodes => _entry.EpisodesInfo.FillerEpisodes ?? new HashSet<int>();
        public HashSet<int> RecapEpisodes => _entry.EpisodesInfo.RecapEpisodes ?? new HashSet<int>();
        public HashSet<int> SkippedEpisodes => _entry.EpisodesInfo.SkippedEpisodes ?? new HashSet<int>();

        public void UpdateEpisodesInfo(EpisodesModel episodesInfo)
        {
            _entry.EpisodesInfo = episodesInfo;
            OnPropertyChanged(nameof(EpisodeCount));
            OnPropertyChanged(nameof(FillerEpisodes));
            OnPropertyChanged(nameof(RecapEpisodes));
            OnPropertyChanged(nameof(SkippedEpisodes));
        }


        public async void MarkNext()
        {
            if (CanMarkNext())
            {
                Watched++;
                LastWatched = DateTime.Now;
                try
                {
                    await _save();
                }
                catch (Exception)
                {
                    //TODO: Handle the exception (e.g., log it, show a message to the user, etc.)  
                }
            }
        }
        public async void MarkWatched(int episodeNumber)
        {
            if (episodeNumber < 0 || episodeNumber > EpisodeCount)
            {
                throw new ArgumentOutOfRangeException(nameof(episodeNumber), "Episode number is out of range.");
            }
            Watched = episodeNumber;
            LastWatched = DateTime.Now;
            try
            {
                await _save();
            }
            catch (Exception)
            {
                //TODO: Handle the exception (e.g., log it, show a message to the user, etc.)
            }
        }

        public async void Delete()
        {
            try
            {
                await _library.RemoveEntryAsync(this);
            }
            catch (Exception)
            {
                //TODO: Handle the exception (e.g., log it, show a message to the user, etc.)
            }
        }
    }
}

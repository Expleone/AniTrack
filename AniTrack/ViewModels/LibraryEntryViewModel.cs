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
        public RelayCommand SkipNextCommand { get; }
        public RelayCommand UnmarkPreviousCommand { get; }
        public RelayCommand SkipEpisodeCommand { get; }
        public static WatchStatus[] StatusOptions { get; } = Enum.GetValues<WatchStatus>();
        public static IEnumerable<int> ScoreOptions { get; } = Enumerable.Range(0, 11);
        public bool _needsToBeScored;
        public bool NeedsToBeScored
        {
            get => _needsToBeScored;
            set => SetProperty(ref _needsToBeScored, value);
        }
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
            
            SkipNextCommand = new RelayCommand(_ => SkipNext(), _ => CanMarkNext());
            SkipEpisodeCommand = new RelayCommand(param =>
            {
                if (param is int episodeNumber)
                {
                    SkipEpisode(episodeNumber);
                }
            }, param => param is int episodeNumber && CanSkipEpisode(episodeNumber));
            UnmarkPreviousCommand = new RelayCommand(_ => UnmarkPrevious(), _ => CanUnmarkPrevious());
            NeedsToBeScored = false;

            UpdatedThisSession = false;
        }

        public bool UpdatedThisSession { get; set; }
        public LibraryEntry Entry { get => _entry; }
        public AnimeModel Anime { get => _entry.Anime; }
        public double MALScore { get => _entry.Anime.Score ?? 0; }
        public double ProgressPercentage
        {
            get
            {
                return (double)Watched / ProgressBarMax * 100;
            }
        }
        public WatchStatus Status
        {
            get => _entry.Status;
            set
            {
                if (_entry.Status != value)
                {
                    if (value == WatchStatus.Completed)
                    {
                        EndDate = DateTime.Now;
                        if (StartDate == null)
                        {
                            StartDate = DateTime.Now;
                        }
                        if (Score == 0)
                        {
                            NeedsToBeScored = true;
                        }
                    }
                    if (value == WatchStatus.Watching && StartDate == null)
                    {
                        StartDate = DateTime.Now;
                    }
                    if (_entry.Status == WatchStatus.Completed && value != WatchStatus.Completed)
                    {
                        EndDate = null;
                    }
                    if (value != WatchStatus.Completed)
                    {
                        NeedsToBeScored = false;
                    }
                    _entry.Status = value;
                    OnPropertyChanged(nameof(Status));
                    OnPropertyChanged(nameof(ChosenStatus));
                }
            }
        }
        public WatchStatus ChosenStatus
        {
            get => Status;
            set
            {
                if (Status != value)
                {
                    ChangeStatus(value);

                }
            }
        }
        private async void ChangeStatus(WatchStatus newStatus)
        {
            var previousStatus = Status;
            var previousEndDate = EndDate;
            var previousStartDate = StartDate;
            var previousNeedsToBeScored = NeedsToBeScored;
            Status = newStatus;
            try
            {
                await _save();
            }
            catch (Exception)
            {
                Status = previousStatus;
                EndDate = previousEndDate;
                StartDate = previousStartDate;
                NeedsToBeScored = previousNeedsToBeScored;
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
                    OnPropertyChanged(nameof(ChosenScore));
                }
            }
        }
        public int ChosenScore
        {
            get => Score;
            set
            {
                if (_entry.Score != value)
                {
                    UpdateScore(value);
                }
            }
        }
        public async void UpdateScore(int newScore)
        {
            var previousScore = Score;
            Score = newScore;
            var previousNeedsToBeScored = NeedsToBeScored;
            NeedsToBeScored = false;
            try
            {
                await _save();
            }
            catch (Exception)
            {
                Score = previousScore;
                NeedsToBeScored = previousNeedsToBeScored;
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
                    OnPropertyChanged(nameof(NotesInput));
                }
            }
        }

        public string NotesInput
        {
            get => Notes ?? string.Empty;
            set
            {
                if (Notes != value)
                {
                    UpdateNotes(value);
                }
            }
        }
        public async void UpdateNotes(string newNotes)
        {
            var previousNotes = Notes;
            Notes = newNotes;
            try
            {
                await _save();
            }
            catch (Exception)
            {
                //Error shown to user in LibraryViewModel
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
                    if (value == _entry.Anime.Episodes)
                        {
                            Status = WatchStatus.Completed;
                        }
                    else if (value > _entry.Watched)
                    {
                        if (StartDate == null)
                        {
                            StartDate = DateTime.Now;
                        }

                        if (Status == WatchStatus.OnHold || Status == WatchStatus.Dropped || Status == WatchStatus.PlanToWatch)
                        {
                            Status = WatchStatus.Watching;
                        }
                        

                    }
                    else if (value < _entry.Watched && Status == WatchStatus.Completed)
                    {
                        Status = WatchStatus.Watching;
                    }

                    _entry.Watched = value;
                    OnPropertyChanged(nameof(Watched));
                    OnPropertyChanged(nameof(WatchedDisplay));
                    OnPropertyChanged(nameof(ProgressBarMax));
                    OnPropertyChanged(nameof(ProgressPercentage));
                }
            }
        }
        public string Title
        {
            get =>  _entry.Anime.TitleEnglish ??  _entry.Anime.Title ?? _entry.Anime.TitleJapanese ?? "Unknown Title";
        }


        public string WatchedDisplay => $"{Watched}/{Anime.Episodes?.ToString() ?? "?"}";

        public int ProgressBarMax => Anime.Episodes ?? (Watched * 2 == 0 ? 1 : Watched * 2);

        public bool CanMarkNext() => !(Watched >= _entry.Anime.Episodes);
        public bool CanUnmarkPrevious() => Watched > 0;
        public bool CanSkipEpisode(int episodeNumber) => episodeNumber >= 1 && episodeNumber <= Watched;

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
                MarkWatched(Watched + 1);
            }
        }

        public async void MarkWatched(int episodeNumber)
        {
            var newSkippedEpisodes = new HashSet<int>(SkippedEpisodes);
            newSkippedEpisodes.RemoveWhere(x => x >= episodeNumber);
            ApplyEpisodesMarksAsync(episodeNumber, newSkippedEpisodes);
        }

        public async void SkipEpisode(int episodeNumber)
        {
            if (CanSkipEpisode(episodeNumber))
            {
                var skippedEpisodesCopy = SkippedEpisodes;
                var newSkippedEpisodes = new HashSet<int>(SkippedEpisodes);
                if (!newSkippedEpisodes.Add(episodeNumber))
                {
                    newSkippedEpisodes.Remove(episodeNumber);
                }
                ApplyEpisodesMarksAsync(Watched, newSkippedEpisodes);
            }
        }
        public async void SkipNext()
        {
            if (CanMarkNext())
            {
                var newSkippedEpisodes = new HashSet<int>(SkippedEpisodes) { Watched + 1 };
                ApplyEpisodesMarksAsync(Watched + 1, newSkippedEpisodes);
            }
        }
        public async void UnmarkPrevious()
        {
            if (CanUnmarkPrevious())
            {
                var skippedEpisodesCopy = SkippedEpisodes;
                var newSkippedEpisodes = new HashSet<int>(SkippedEpisodes);
                newSkippedEpisodes.Remove(Watched);
                ApplyEpisodesMarksAsync(Watched-1, newSkippedEpisodes);
            }
            
        }
        public async void ApplyEpisodesMarksAsync(int episodeNumber, HashSet<int>? skippedEpisodes)
        {
            if (episodeNumber < 0 || episodeNumber > _entry.Anime.Episodes)
            {
                throw new ArgumentOutOfRangeException(nameof(episodeNumber), "Episode number is out of range.");
            }
            var episodesInfoCopy= _entry.EpisodesInfo;
            var watchedCopy = Watched;
            var lastWatchedCopy = LastWatched;
            var startDateCopy = StartDate;
            var endDateCopy = EndDate;
            var statusCopy = Status;
            var previousNeedsToBeScored = NeedsToBeScored;
            Watched = episodeNumber;
            if (skippedEpisodes != null)
            {
                var newEpisodesInfo = new EpisodesModel(EpisodeCount, FillerEpisodes, RecapEpisodes, skippedEpisodes);
                UpdateEpisodesInfo(newEpisodesInfo);
            }
            
            if (episodeNumber > watchedCopy && (!skippedEpisodes?.Contains(episodeNumber) ?? true))
            {
                LastWatched = DateTime.Now;
            }
            try
            {
                await _save();
            }
            catch (Exception)
            {

                //TODO: Handle the exception (e.g., log it, show a message to the user, etc.)
                Watched = watchedCopy;
                Status = statusCopy;
                LastWatched = lastWatchedCopy;
                StartDate = startDateCopy;
                EndDate = endDateCopy;
                NeedsToBeScored = previousNeedsToBeScored;

                if (skippedEpisodes != null)
                {
                    UpdateEpisodesInfo(episodesInfoCopy);
                }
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

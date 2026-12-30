using AniTrack.Models;
using AniTrack.Services;
using AniTrack.Support;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;

namespace AniTrack.ViewModels
{

    public record StatusOption(string DisplayName, WatchStatus? Status);
    public record SortOption(string DisplayName, string PropertyName, ListSortDirection Direction);

    public class LibraryViewModel : ViewModelBase
    {
        public ObservableCollection<LibraryEntryViewModel> Items { get; } = new ObservableCollection<LibraryEntryViewModel>();
        private readonly ILibraryStorage _storage;
        private bool _isLoading;
        private LibraryEntryViewModel? _selectedEntry;
        private string? _filterText;
        public StatusOption[] StatusOptions { get; } =
        [
            new StatusOption("All", null),
            new StatusOption("Watching", WatchStatus.Watching),
            new StatusOption("Completed", WatchStatus.Completed),
            new StatusOption("On Hold", WatchStatus.OnHold),
            new StatusOption("Dropped", WatchStatus.Dropped),
            new StatusOption("Plan to Watch", WatchStatus.PlanToWatch)
        ];
        private StatusOption _filterStatus = new StatusOption("All", null);
        private SortOption _currentSortDescription = new SortOption("Last Watched ⬇", nameof(LibraryEntryViewModel.LastWatched), ListSortDirection.Descending);
        public SortOption[] SortOptions { get; } =
        [
            new SortOption("A-Z", nameof(LibraryEntryViewModel.Title), ListSortDirection.Ascending),
            new SortOption("Z-A", nameof(LibraryEntryViewModel.Title), ListSortDirection.Descending),
            new SortOption("Score ⬇", nameof(LibraryEntryViewModel.Score), ListSortDirection.Descending),
            new SortOption("Score ⬆", nameof(LibraryEntryViewModel.Score), ListSortDirection.Ascending),
            new SortOption("MAL Score ⬇", nameof(LibraryEntryViewModel.MALScore), ListSortDirection.Descending),
            new SortOption("MAL Score ⬆", nameof(LibraryEntryViewModel.MALScore), ListSortDirection.Ascending),
            new SortOption("Last Watched ⬇", nameof(LibraryEntryViewModel.LastWatched), ListSortDirection.Descending),
            new SortOption("Last Watched ⬆", nameof(LibraryEntryViewModel.LastWatched), ListSortDirection.Ascending),
            new SortOption("Progress ⬇", nameof(LibraryEntryViewModel.ProgressPercentage), ListSortDirection.Descending),
            new SortOption("Progress ⬆", nameof(LibraryEntryViewModel.ProgressPercentage), ListSortDirection.Ascending)
        ];
        private readonly IAnimeApi _animeApi;
        private readonly IDialogService _dialogService;

        public bool IsLoading { get => _isLoading; private set => SetProperty(ref _isLoading, value); }
        public RelayCommand ExportCommand { get; }
        public RelayCommand ImportCommand { get; }
        public ICollectionView? ItemsView { get; private set; }
        private Task SaveAllAsync()
        {
            List<LibraryEntry> entries = Items.Select(vm => vm.Entry).ToList();
            return _storage.SaveAsync(entries);
        }
        public async Task LoadAsync()
        {
            IsLoading = true;
            try
            {
                List<LibraryEntry> entries = await _storage.LoadAsync();
                Items.Clear();
                entries = entries.OrderByDescending(e => e.LastWatched).ToList();
                foreach (var entry in entries)
                {
                    Items.Add(new LibraryEntryViewModel(entry, SaveAllWithErrorHandlingAsync, this));
                }
            }
            catch (LibraryDamagedException ex)
            {
                Items.Clear();
                _dialogService.ShowError($"{ex.Message} A new library has been created.", "Library Corrupted");
            }
            IsLoading = false;
        }
        public LibraryViewModel( ILibraryStorage storage, IAnimeApi animeApi, IDialogService dialogService)
        {
            _storage = storage;
            _animeApi = animeApi;
            _dialogService = dialogService;
            ExportCommand = new RelayCommand(_ => ExportLibraryAsync());
            ImportCommand = new RelayCommand(_ => ImportLibraryAsync());
            ItemsView = CollectionViewSource.GetDefaultView(Items);
            ItemsView.Filter = item => FilterItem(item);
            ItemsView.SortDescriptions.Clear();
            ItemsView.SortDescriptions.Add(new SortDescription(_currentSortDescription.PropertyName, _currentSortDescription.Direction));
        }

        public LibraryEntryViewModel? SelectedEntry
        {
            get => _selectedEntry;
            set {
                _selectedEntry?.NeedsToBeScored = false;
                if (SetProperty(ref _selectedEntry, value))
                {
                    OnPropertyChanged(nameof(Details));
                    if (value != null)
                    {
                       
                        _ = UpdateAnimeDetailsAsync(value);
                    }
                }
                
            }
        }

        public string? FilterText
        {
            get => _filterText;
            set
            {
                if (SetProperty(ref _filterText, value))
                {
                    ItemsView?.Refresh();
                }
            }
        }
        public StatusOption FilterStatus
        {
            get => _filterStatus;
            set
            {
                if (SetProperty(ref _filterStatus, value))
                {
                    ItemsView?.Refresh();
                }
            }
        }
        public SortOption CurrentSortDescription
        {
            get => _currentSortDescription;
            set
            {
                if (SetProperty(ref _currentSortDescription, value))
                {
                    ItemsView?.SortDescriptions.Clear();
                    ItemsView?.SortDescriptions.Add(new SortDescription(value.PropertyName, value.Direction));
                }
            }
        }

        private bool FilterItem(object item)
        {
            if (item is LibraryEntryViewModel entry)
            {
                bool matchesText = string.IsNullOrWhiteSpace(FilterText) ||
                                   entry.Title.Contains(FilterText.Trim(), StringComparison.OrdinalIgnoreCase);
                bool matchesStatus = FilterStatus.Status == null || entry.Status == FilterStatus.Status;
                return matchesText && matchesStatus;
            }
            return false;
        }

        


        public async Task UpdateAnimeDetailsAsync(LibraryEntryViewModel entryViewModel)
        {
            
            if (entryViewModel.UpdatedThisSession)
            {
                return;
            }
            try
            {
                var response = await _animeApi.GetAnimeDetailsAsync(entryViewModel.Anime.MalId);
                int? lastEpisodeNumber = await _animeApi.GetLastEpisodeNumberAsync(entryViewModel.Anime.MalId);
                var fillerEpisodes = await _animeApi.GetFillerEpisodesAsync(entryViewModel.Anime.MalId);
                var recapEpisodes = await _animeApi.GetRecapEpisodesAsync(entryViewModel.Anime.MalId);
                if (response != null)
                {
                    entryViewModel.UpdateAnimeDetails(response);
                    var episodeInfo = new EpisodesModel(lastEpisodeNumber, fillerEpisodes, recapEpisodes, entryViewModel.SkippedEpisodes);
                    entryViewModel.UpdateEpisodesInfo(episodeInfo);
                    await SaveAllAsync();
                    entryViewModel.UpdatedThisSession = true;
                }
                
                
            }
            catch (Exception)
            {
                // Do nothing, just keep the old details if the API call fails
            }
        }
        public async Task AddEntryAsync(AnimeModel anime)
        {
            var entry = new LibraryEntry(anime, WatchStatus.PlanToWatch)
            {
                Score = 0,
                Notes = string.Empty,
                StartDate = null,
                EndDate = null,
                LastWatched = null,
                Watched = 0
            };
            var entryViewModel = new LibraryEntryViewModel(entry, SaveAllWithErrorHandlingAsync, this);
            Items.Add(entryViewModel);
            try
            {
                await SaveAllWithErrorHandlingAsync();
            }
            catch
            {
                Items.Remove(entryViewModel);
                throw;
            }
        }
        public LibraryEntryViewModel? Details => SelectedEntry;

        public async Task SaveAllWithErrorHandlingAsync()
        {
            try
            {
                await SaveAllAsync();
            }
            catch (Exception)
            {
                _dialogService.ShowError("Your change couldn't be saved. Check that the disk isn't full and that no other program is using the library file, then try again.", "Save Error");
                throw;
            }
        }
        public async Task RemoveEntryAsync(LibraryEntryViewModel entryViewModel)
        {
            if (_dialogService.Confirm($"Remove '{entryViewModel.Title}' from your library?\nYour progress will be lost.", "Confirm Removal"))
            {
                var entryPosition = Items.IndexOf(entryViewModel);
                Items.Remove(entryViewModel);
                try
                {
                    await SaveAllWithErrorHandlingAsync();
                    if (SelectedEntry == entryViewModel)
                        SelectedEntry = null;
                }
                catch
                {
                    Items.Insert(entryPosition, entryViewModel);
                    throw;
                }
            }
        }

        public async void ExportLibraryAsync()
        {
            try
            {
                var filePath = _dialogService.AskSavePath("AniTrackLibrary.json");
                if (filePath == null)
                {
                    return; // User cancelled the dialog
                }
                List<LibraryEntry> entries = Items.Select(vm => vm.Entry).ToList();
                await _storage.ExportAsync(entries, filePath);
            }
            catch (Exception)
            {
                _dialogService.ShowError("Your library couldn't be exported. Try another folder or file name.", "Export Error");
            }
        }

        public async void ImportLibraryAsync()
        {
            try
            {
                var filePath = _dialogService.AskOpenPath("AniTrackLibrary.json");
                if (filePath == null)
                {
                    return; // User cancelled the dialog
                }
                List<LibraryEntry> importedEntries = await _storage.ImportAsync(filePath);
                if (!_dialogService.Confirm($"Replace your {Items.Count} shows with {importedEntries.Count} shows from this file?", "Confirm Import"))
                {
                    return; // User cancelled the import
                }
                var oldEntries = Items.ToList();
                SelectedEntry = null;
                Items.Clear();
                var entries = importedEntries.OrderByDescending(e => e.LastWatched).ToList();
                foreach (var entry in entries)
                {
                    Items.Add(new LibraryEntryViewModel(entry, SaveAllWithErrorHandlingAsync, this));
                }
                try
                {
                    await SaveAllWithErrorHandlingAsync();
                }
                catch
                {
                    Items.Clear();
                    foreach (var entry in oldEntries)
                    {
                        Items.Add(entry);
                    }
                }
                
            }
            catch (Exception)
            {
                _dialogService.ShowError("Your library couldn't be imported. Check that the file is a valid AniTrack library file.", "Import Error");
            }
        }

    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using AniTrack.Models;
using System.Collections.ObjectModel;
using AniTrack.Services;
using AniTrack.Support;

namespace AniTrack.ViewModels
{
    public class LibraryViewModel : ViewModelBase
    {
        public ObservableCollection<LibraryEntryViewModel> Items { get; } = new ObservableCollection<LibraryEntryViewModel>();
        private readonly ILibraryStorage _storage;
        private bool _isLoading;
        public bool IsLoading { get => _isLoading; private set => SetProperty(ref _isLoading, value); }
        private Task SaveAllAsync()
        {
            List<LibraryEntry> entries = Items.Select(vm => vm.Entry).ToList();
            return _storage.SaveAsync(entries);
        }
        public async Task LoadAsync()
        {
            IsLoading = true;
            List<LibraryEntry> entries = await _storage.LoadAsync();
            Items.Clear();
            entries = entries.OrderByDescending(e => e.LastWatched).ToList();
            foreach (var entry in entries)
            {
                Items.Add(new LibraryEntryViewModel(entry, SaveAllAsync, this));
            }
            IsLoading = false;
        }
        public LibraryViewModel( ILibraryStorage storage)
        {
            _storage = storage;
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
            var entryViewModel = new LibraryEntryViewModel(entry, SaveAllAsync, this);
            Items.Add(entryViewModel);
            try
            {
                await SaveAllAsync();
            }
            catch
            {
                Items.Remove(entryViewModel);
                throw;
            }
        }

    }
}

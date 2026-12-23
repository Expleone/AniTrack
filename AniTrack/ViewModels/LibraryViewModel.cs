using System;
using System.Collections.Generic;
using System.Linq;
using AniTrack.Models;
using System.Collections.ObjectModel;
using AniTrack.Services;

namespace AniTrack.ViewModels
{
    public class LibraryViewModel
    {
        public ObservableCollection<LibraryEntryViewModel> Items { get; } = new ObservableCollection<LibraryEntryViewModel>();
        private readonly ILibraryStorage _storage;
        private Task SaveAllAsync()
        {
            List<LibraryEntry> entries = Items.Select(vm => vm.Entry).ToList();
            return _storage.SaveAsync(entries);
        }
        public async Task LoadAsync()
        {
            List<LibraryEntry> entries = await _storage.LoadAsync();
            Items.Clear();
            entries = entries.OrderByDescending(e => e.LastWatched).ToList();
            foreach (var entry in entries)
            {
                Items.Add(new LibraryEntryViewModel(entry, SaveAllAsync, this));
            }
        }
        public LibraryViewModel( ILibraryStorage storage)
        {
            _storage = storage;
        }


    }
}

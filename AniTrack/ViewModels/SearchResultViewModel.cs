using AniTrack.Models;
using AniTrack.Services;
using AniTrack.Support;
using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.ViewModels
{
    public class SearchResultViewModel : ViewModelBase
    {
        private readonly AnimeModel _anime;
        private readonly LibraryViewModel _library;
        public RelayCommand AddToLibraryCommand { get; }

        public SearchResultViewModel(AnimeModel anime, LibraryViewModel library)
        {
            _anime = anime;
            _library = library;
            AddToLibraryCommand = new RelayCommand(_ => AddToLibrary(), _ => CanAddToLibrary());
            Info = $"{Type} • {Episodes} ep • {Year}";
        }

        public AnimeModel Anime { get => _anime; }
        public float? Score
        {
            get => _anime.Score;
        }

        public string? ImageUrl
        {
            get => _anime.ImageUrl;
        }

        public string Title
        {
            get => _anime.Title ?? _anime.TitleEnglish ?? _anime.TitleJapanese ?? "Unknown Title";
        }
        public string Type
        {
            get => _anime.Type ?? "N/A";
        }
        public string Episodes
        {
            get => _anime.Episodes?.ToString() ?? "?";
        }
        public string Year
        {
            get => _anime.Year?.ToString() ?? "N/A";
        }

        private string _info = string.Empty;
        public string Info
        {
            get => _info;
            private set => SetProperty(ref _info, value);
        }



        public bool CanAddToLibrary() {
            return !_library.Items.Any(item => item.Anime.MalId == _anime.MalId);
        }

        public async void AddToLibrary()
        {
            if (CanAddToLibrary())
            {
                try
                {
                    await _library.AddEntryAsync(_anime);
                }
                catch (Exception)
                {
                    // Handle the exception, e.g., log it or show an error message
                }
            }
        }

    }
}

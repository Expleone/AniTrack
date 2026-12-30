using AniTrack.Services;
using AniTrack.Support;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace AniTrack.ViewModels
{
    public class SearchViewModel : ViewModelBase
    {
        public ObservableCollection<SearchResultViewModel> SearchResults { get; } = new ObservableCollection<SearchResultViewModel>();
        private IAnimeApi _animeApi;
        private string _searchQuery = string.Empty;
        private LibraryViewModel _library{ get; }
        public RelayCommand SearchCommand{ get; }
        public RelayCommand NextPageCommand { get; }
        public RelayCommand PreviousPageCommand { get; }
        private int _currentPage = 1;
        private bool _isSearching = false;
        private int _totalPages = 1;
        private string _errorMessage = string.Empty;
        private string _lastQuery = string.Empty;
        private SearchResultViewModel? _selectedSearchResult;

        private bool _NothingFound = false;
        private bool _haveSearched = false;

        public SearchViewModel(IAnimeApi animeApi, LibraryViewModel library)
        {
            _animeApi = animeApi;
            _library = library;
            SearchCommand = new RelayCommand(_ => Search(SearchQuery, 1), _ => CanSearch());
            NextPageCommand = new RelayCommand(_ => Search(_lastQuery, CurrentPage + 1), _ => CanNextPage());
            PreviousPageCommand = new RelayCommand(_ => Search(_lastQuery, CurrentPage - 1), _ => CanPreviousPage());
            _library.Items.CollectionChanged += (_, _) => PreviewChanged();
        }
        public string SearchQuery
        {
            get => _searchQuery;
            set => SetProperty(ref _searchQuery, value);
        }

        public bool IsSearching
        {
            get => _isSearching;
            private set => SetProperty(ref _isSearching, value);
        }

        public int CurrentPage
        {
            get => _currentPage;
            private set => SetProperty(ref _currentPage, value);
        }
        public int TotalPages
        {
            get => _totalPages;
            private set => SetProperty(ref _totalPages, value);
        }
        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetProperty(ref _errorMessage, value);
        }
        public bool NothingFound
        {
            get => _NothingFound;
            private set => SetProperty(ref _NothingFound, value);
        }
        public bool HaveSearched
        {
            get => _haveSearched;
            private set => SetProperty(ref _haveSearched, value);
        }
        private string _pageInfo = string.Empty;
        public string PageInfo
        {
            get => _pageInfo;
            private set => SetProperty(ref _pageInfo, value);
        }
        public SearchResultViewModel? SelectedSearchResult
        {
            get => _selectedSearchResult;
            set {
                if (SetProperty(ref _selectedSearchResult, value))
                    PreviewChanged();

            }
        }

        public bool CanSearch() => !string.IsNullOrWhiteSpace(SearchQuery) && !IsSearching;

        public bool CanNextPage() => CurrentPage < TotalPages && !IsSearching ;

        public bool CanPreviousPage() => CurrentPage > 1 && !IsSearching;

        public object? Details => _library.Items.FirstOrDefault(item => item.Anime.MalId == SelectedSearchResult?.Anime.MalId)
            ?? (object?) SelectedSearchResult;

        public async void Search(string query, int page)
        {
            ErrorMessage = string.Empty;
            IsSearching = true;
            
            HaveSearched = true;
            try
            {
                NothingFound = false;
                var response = await _animeApi.SearchAnimeAsync(query, page);
                SearchResults.Clear();
                foreach (var anime in response.Results)
                {
                    SearchResults.Add(new SearchResultViewModel(anime, _library));
                }
                TotalPages = response.NumberOfPages;
                NothingFound = !response.Results.Any();
                _lastQuery = query;
                PageInfo = $"Page {response.CurrentPage} of {response.NumberOfPages}";
                CurrentPage = response.CurrentPage;
            }
            catch (AnimeApiException ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsSearching = false;
                SearchCommand.RaiseCanExecuteChanged();
                NextPageCommand.RaiseCanExecuteChanged();
                PreviousPageCommand.RaiseCanExecuteChanged();
            }
        }
        public async void PreviewChanged()
        {
            OnPropertyChanged(nameof(Details));
            if (Details is LibraryEntryViewModel libraryEntry)
            {
                await _library.UpdateAnimeDetailsAsync(libraryEntry);
            }
        }
    }
}


using System.Windows.Input;
using AniTrack.Support;
using AniTrack.Models;
using AniTrack.Services;



namespace AniTrack.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public LibraryViewModel LibraryViewModel { get; }
        public SearchViewModel SearchViewModel { get; }
        private ViewModelBase _currentViewModel;
        public ViewModelBase CurrentViewModel { get => _currentViewModel; set => SetProperty(ref _currentViewModel, value); }
        public ICommand OpenPageCommand { get; }
        private readonly IThemeService _themeService;
        private bool _isDarkTheme = false;
        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (value != IsDarkTheme)
                {
                    _isDarkTheme = value;
                    _themeService.SetDark(value);
                    OnPropertyChanged(nameof(IsDarkTheme));
                }
            }
        }
        public MainViewModel(LibraryViewModel libraryViewModel, SearchViewModel searchViewModel, IThemeService themeService)
        {
            _currentViewModel = libraryViewModel;
            _themeService = themeService;

            LibraryViewModel = libraryViewModel;
            SearchViewModel = searchViewModel;
            OpenPageCommand = new RelayCommand(page => CurrentViewModel = (ViewModelBase)page!);
        }
    }
}

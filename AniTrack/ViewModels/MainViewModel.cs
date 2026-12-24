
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
        public MainViewModel(LibraryViewModel libraryViewModel, SearchViewModel searchViewModel)
        {
            _currentViewModel = libraryViewModel;
            
            LibraryViewModel = libraryViewModel;
            SearchViewModel = searchViewModel;
            OpenPageCommand = new RelayCommand(page => CurrentViewModel = (ViewModelBase)page!);
        }
    }
}

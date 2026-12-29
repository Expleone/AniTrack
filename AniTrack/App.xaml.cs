using System.Configuration;
using System.Data;
using System.Windows;
using AniTrack.Services;
using AniTrack.ViewModels;


namespace AniTrack
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        override protected async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var storage = new JsonLibraryStorage();
            var dialogService = new DialogService();
            var animeApi = new TenraiApi();
            LibraryViewModel libraryViewModel = new LibraryViewModel(storage, animeApi, dialogService);
            

            var searchViewModel = new SearchViewModel(animeApi, libraryViewModel);
            var themeService = new ThemeServise();
            var mainViewModel = new MainViewModel(libraryViewModel, searchViewModel, themeService);
            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };
            mainWindow.Show();
            try
            {
                
                await libraryViewModel.LoadAsync();
            }
            catch (Exception)
            {
                dialogService.ShowError("Your library couldn't be opened. Close other programs that may be using it, then start AniTrack again.", "Loading Error");
                Shutdown();
            }
        }

    }
   
}

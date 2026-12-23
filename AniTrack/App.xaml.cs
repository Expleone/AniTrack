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
            var libraryViewModel = new LibraryViewModel(storage);
            var mainViewModel = new MainViewModel(libraryViewModel);
            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };
            mainWindow.Show();
            await libraryViewModel.LoadAsync();
        }

    }
   
}

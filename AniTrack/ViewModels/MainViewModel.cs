using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using AniTrack.Support;
using AniTrack.Models;
using AniTrack.Services;



namespace AniTrack.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public LibraryViewModel LibraryViewModel { get; set; }

        public MainViewModel(LibraryViewModel libraryViewModel)
        {
            
            LibraryViewModel = libraryViewModel;
        }
    }
}

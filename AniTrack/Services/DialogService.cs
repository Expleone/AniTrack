using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace AniTrack.Services
{
    public class DialogService : IDialogService
    {
        public bool Confirm(string message, string title)
        {
            return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
        }
        public void ShowError(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public string? AskSavePath(string suggestedName)
        {
            var dialog = new SaveFileDialog
            {
                FileName = suggestedName,
                Filter = "JSON files (*.json)|*.json"
            };
            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }
        public string? AskOpenPath(string suggestedName)
        {
            var dialog = new OpenFileDialog
            {
                FileName = suggestedName,
                Filter = "JSON files (*.json)|*.json"
            };
            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Services
{
    public interface IDialogService
    {
        bool Confirm(string message, string title);
        void ShowError(string message, string title);
        string? AskSavePath(string suggestedName);
        string? AskOpenPath(string suggestedName);
    }

}

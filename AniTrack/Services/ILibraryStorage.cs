using System;
using System.Collections.Generic;
using System.Text;
using AniTrack.Models;

namespace AniTrack.Services
{
    public interface ILibraryStorage
    {
        Task<List<LibraryEntry>> LoadAsync();
        Task SaveAsync(List<LibraryEntry> entries);
        Task ExportAsync(List<LibraryEntry> entries, string filePath);
        Task<List<LibraryEntry>> ImportAsync(string filePath);
    }
}

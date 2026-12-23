using AniTrack.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace AniTrack.Services
{
    public class JsonLibraryStorage : ILibraryStorage
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        private readonly string _dir;
        private readonly string _path;

        public JsonLibraryStorage()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _dir = Path.Combine(appData, "AniTrack");
            _path = Path.Combine(_dir, "library.json");
        }

        public async Task<List<LibraryEntry>> LoadAsync()
        {
            if (!File.Exists(_path))
            {
                return new List<LibraryEntry>();
            }

            await using FileStream stream = File.OpenRead(_path);
            List<LibraryEntry> library = await JsonSerializer.DeserializeAsync<List<LibraryEntry>>(stream, JsonOptions)
                ?? new List<LibraryEntry>();
            return library;
        }

        public async Task SaveAsync(List<LibraryEntry> entries)
        {
            Directory.CreateDirectory(_dir);
            await using FileStream stream = File.Create(_path);
            await JsonSerializer.SerializeAsync(stream, entries, JsonOptions);
        }
    }
}
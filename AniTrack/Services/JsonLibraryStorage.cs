using AniTrack.Models;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AniTrack.Services
{

    public class JsonLibraryStorage : ILibraryStorage
    {
        private readonly SemaphoreSlim _gate = new(1, 1);
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }, RespectRequiredConstructorParameters = true };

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

            try
            {
                await using FileStream stream = File.OpenRead(_path);
                return await JsonSerializer.DeserializeAsync<List<LibraryEntry>>(stream, JsonOptions)
                    ?? new List<LibraryEntry>();
            }
            catch (JsonException ex)
            {
                string backupPath = $"{_path}.corrupt";
                File.Move(_path, backupPath, overwrite: true);
                throw new LibraryDamagedException($"The library file is corrupted and has been moved to {backupPath}.", ex);

            }
        }

        public async Task SaveAsync(List<LibraryEntry> entries)
        {
            await _gate.WaitAsync();
            try
            {
                Directory.CreateDirectory(_dir);
                await using (FileStream stream = File.Create($"{_path}.tmp"))
                {
                    await JsonSerializer.SerializeAsync(stream, entries, JsonOptions);
                }
                File.Move($"{_path}.tmp", _path, overwrite: true);
            }
            finally
            {
                _gate.Release();
            }
        }

        public async Task ExportAsync(List<LibraryEntry> entries, string filePath)
        {
            await using FileStream stream = File.Create(filePath);
            await JsonSerializer.SerializeAsync(stream, entries, JsonOptions);
        }

        public async Task<List<LibraryEntry>> ImportAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file {filePath} does not exist.");
            }
            try
            {
                await using FileStream stream = File.OpenRead(filePath);
                var entries = await JsonSerializer.DeserializeAsync<List<LibraryEntry>>(stream, JsonOptions);
                return entries ?? new List<LibraryEntry>();

            }
            catch (JsonException ex)
            {
                throw new LibraryDamagedException($"The file {filePath} is corrupted and cannot be imported.", ex);
            }
        }
    }
}
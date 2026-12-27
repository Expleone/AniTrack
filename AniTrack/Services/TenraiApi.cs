using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using AniTrack.Models;

namespace AniTrack.Services
{
    public class TenraiApi : IAnimeApi
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        private readonly HttpClient _http = new()
        {
            BaseAddress = new Uri("https://api.tenrai.org/v1/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        private readonly SemaphoreSlim _gate = new(1, 1); 

        private async Task<T?> GetAsync<T>(string url)
        {
            await _gate.WaitAsync();
            try
            {
                return await _http.GetFromJsonAsync<T>(url, Options);
            } 
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                throw new AnimeApiException("Too many requests. Please try again later.", ex);
            }
            catch (HttpRequestException ex)
            {
                if (ex.StatusCode == null)
                {
                    throw new AnimeApiException("No internet connection. Check it and try again.", ex);
                }
                throw new AnimeApiException("The anime service has a problem right now. Try again in a few minutes.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new AnimeApiException("The anime service took too long to answer. Try again.", ex);
            }
            catch (JsonException ex)
            {
                throw new AnimeApiException("The anime service sent an answer AniTrack can't read. Try again later.", ex);
            }
            finally
            {
                await Task.Delay(300);   // pause before the next request
                _gate.Release();
            }
        }


        public async Task<AnimeSearchResult> SearchAnimeAsync(string query, int page)
        {
            string url = $"anime?q={Uri.EscapeDataString(query)}&limit=25&page={page}&sfw";
            AnimeSearchResponse? response;
            response = await GetAsync<AnimeSearchResponse>(url);


            AnimeSearchResult result = new AnimeSearchResult(
                response?.Pagination?.LastVisiblePage ?? 0,
                response?.Pagination?.CurrentPage ?? 0,
                response?.Data?.ConvertAll(dto => new AnimeModel(dto.MalId, dto.Episodes)
                {
                    Url = dto.Url,
                    ImageUrl = dto.Images?.Jpg?.ImageUrl,
                    ImageUrlSmall = dto.Images?.Jpg?.SmallImageUrl,
                    Title = dto.Title,
                    TitleEnglish = dto.TitleEnglish,
                    TitleJapanese = dto.TitleJapanese,
                    Type = dto.Type,
                    Status = dto.Status,
                    Duration = dto.Duration,
                    Rating = dto.Rating,
                    Score = dto.Score,
                    ScoredBy = dto.ScoredBy,
                    Synopsis = dto.Synopsis,
                    Year = dto.Year,
                    Season = dto.Season,
                    Popularity = dto.Popularity,
                    Members = dto.Members,
                    Rank = dto.Rank,
                    Genres = dto.Genres?.ConvertAll(g => new AnimeGenreModel
                    {
                        MalId = g.MalId,
                        Type = g.Type,
                        Name = g.Name,
                        Url = g.Url
                    }) ?? new List<AnimeGenreModel>()
                }) ?? new List<AnimeModel>()
            );
            return result;
        }

        public async Task<AnimeModel?> GetAnimeDetailsAsync(ulong malId)
        {
            string url = $"anime/{malId}";
            AnimeDetailsResponse? response;
            response = await GetAsync<AnimeDetailsResponse>(url);

            AnimeDto? dto = response?.Data;
            if (dto == null)
            {
                return null;
            }
            return new AnimeModel(dto.MalId, dto.Episodes)
            {
                Url = dto.Url,
                ImageUrl = dto.Images?.Jpg?.ImageUrl,
                ImageUrlSmall = dto.Images?.Jpg?.SmallImageUrl,
                Title = dto.Title,
                TitleEnglish = dto.TitleEnglish,
                TitleJapanese = dto.TitleJapanese,
                Type = dto.Type,
                Status = dto.Status,
                Duration = dto.Duration,
                Rating = dto.Rating,
                Score = dto.Score,
                ScoredBy = dto.ScoredBy,
                Synopsis = dto.Synopsis,
                Year = dto.Year,
                Season = dto.Season,
                Popularity = dto.Popularity,
                Members = dto.Members,
                Rank = dto.Rank,
                Genres = dto.Genres?.ConvertAll(g => new AnimeGenreModel
                {
                    MalId = g.MalId,
                    Type = g.Type,
                    Name = g.Name,
                    Url = g.Url
                }) ?? new List<AnimeGenreModel>()
            };
        }

        public async Task<EpisodePage> GetEpisodesAsync(ulong malId, int page, string? filter)
        {
            if (filter == null) filter = string.Empty;
            string url = $"anime/{malId}/episodes?page={page}&{filter}";
            EpisodePageResponse? response;
            response = await GetAsync<EpisodePageResponse>(url);
            return new EpisodePage(
                response?.Pagination?.LastVisiblePage ?? 0,
                page,
                response?.Data?.ConvertAll(dto => new EpisodeModel
                {
                    EpisodeNumber = dto.MalId,
                    Title = dto.Title,
                    IsFiller = dto.Filler,
                    IsRecap = dto.Recap
                }) ?? new List<EpisodeModel>()
            );
        }

        public async Task<int?> GetLastEpisodeNumberAsync(ulong malId)
        {
            EpisodePage lastPage = await GetEpisodesAsync(malId, 1, "sort=desc");
            if (lastPage.Episodes.Count == 0)
            {
                return null;
            }
            return lastPage.Episodes[0].EpisodeNumber;
        }

        public async Task<HashSet<int>> GetFillerEpisodesAsync(ulong malId)
        {
            HashSet<int> fillerEpisodes = new HashSet<int>();
            int page = 1;
            while (true)
            {
                EpisodePage episodePage = await GetEpisodesAsync(malId, page, "filler=true");
                foreach (var episode in episodePage.Episodes)
                {
                    fillerEpisodes.Add(episode.EpisodeNumber);
                }
                if (page >= episodePage.NumberOfPages)
                {
                    break;
                }
                page++;
            }
            return fillerEpisodes;
        }
        public async Task<HashSet<int>> GetRecapEpisodesAsync(ulong malId)
        {
            HashSet<int> recapEpisodes = new HashSet<int>();
            int page = 1;
            while (true)
            {
                EpisodePage episodePage = await GetEpisodesAsync(malId, page, "recap=true");
                foreach (var episode in episodePage.Episodes)
                {
                    recapEpisodes.Add(episode.EpisodeNumber);
                }
                if (page >= episodePage.NumberOfPages)
                {
                    break;
                }
                page++;

            }
            return recapEpisodes;
        }
    }
    
}

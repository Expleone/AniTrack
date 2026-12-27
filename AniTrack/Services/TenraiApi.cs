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
        public async Task<AnimeSearchResult> SearchAnimeAsync(string query, int page)
        {
            string url = $"anime?q={Uri.EscapeDataString(query)}&limit=25&page={page}&sfw";
            AnimeSearchResponse? response;
            try{
                    response = await _http.GetFromJsonAsync<AnimeSearchResponse>(url, Options);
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
            try
            {
                response = await _http.GetFromJsonAsync<AnimeDetailsResponse>(url, Options);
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

        public async Task<EpisodePage> GetEpisodesAsync(ulong malId, int page)
        {
            string url = $"anime/{malId}/episodes?page={page}";
            EpisodePageResponse? response;
            try
            {
                response = await _http.GetFromJsonAsync<EpisodePageResponse>(url, Options);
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
    }
}

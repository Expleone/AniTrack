using System;
using System.Collections.Generic;
using System.Text;
using AniTrack.Models;

namespace AniTrack.Services
{
    public interface IAnimeApi
    {
        public Task<AnimeSearchResult> SearchAnimeAsync(string query, int page);
        public Task<AnimeModel?> GetAnimeDetailsAsync(ulong malId);

        public Task<EpisodePage> GetEpisodesAsync(ulong malId, int page);
    }
}

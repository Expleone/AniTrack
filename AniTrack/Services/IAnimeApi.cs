using System;
using System.Collections.Generic;
using System.Text;
using AniTrack.Models;

namespace AniTrack.Services
{
    public interface IAnimeApi
    {
        public Task<AnimeSearchResult> SearchAnimeAsync(string query, int page);
    }
}

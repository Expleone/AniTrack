using System;
using System.Collections.Generic;
using System.Text;
using AniTrack.Models;

namespace AniTrack.Services
{
    public class AnimeSearchResult
    {
        public int NumberOfPages { get; }
        public int CurrentPage { get; }
        public List<AnimeModel> Results { get; }

        public AnimeSearchResult(int numberOfPages, int currentPage, List<AnimeModel> results)
        {
            this.NumberOfPages = numberOfPages;
            this.CurrentPage = currentPage;
            this.Results = results;
        }

    }
}

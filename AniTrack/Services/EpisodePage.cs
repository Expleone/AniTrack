using AniTrack.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Services
{
    public class EpisodePage
    {
        public int NumberOfPages { get; }
        public int CurrentPage { get; }
        public List<EpisodeModel> Episodes { get; }

        public EpisodePage(int numberOfPages, int currentPage, List<EpisodeModel> results)
        {
            this.NumberOfPages = numberOfPages;
            this.CurrentPage = currentPage;
            this.Episodes = results;
        }
    }
}

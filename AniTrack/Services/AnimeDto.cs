using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Services
{
    public class AnimeDto
    {
        public ulong MalId { get; set; }
        public string? Url { get; set; }
        public ImagesDto? Images { get; set; }
        public string? Title { get; set; }
        public string? TitleEnglish { get; set; }
        public string? TitleJapanese { get; set; }
        public string? Type { get; set; }
        public int? Episodes { get; set; }
        public string? Status { get; set; }
        public string? Duration { get; set; }
        public string? Rating { get; set; }
        public float? Score { get; set; }
        public int? ScoredBy { get; set; }
        public string? Synopsis { get; set; }
        public int? Year { get; set; }
        public string? Season { get; set; }
        public int? Rank { get; set; }
        public int? Popularity { get; set; }
        public ulong? Members { get; set; }
        public List<GenresDto>? Genres { get; set; }

    }

    public class GenresDto
    {
        public int MalId { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
    }
}

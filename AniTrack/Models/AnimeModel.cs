using System;
using System.Collections.Generic;
using System.Text;
namespace AniTrack.Models
{
    public class AnimeModel
    {
        public AnimeModel(ulong MalId, int? Episodes)
        {
            _mal_id = MalId;
            _episodes = Episodes;
        }

        
        private ulong _mal_id;
        private string? _url;
        private string? _image_url;
        private string? _image_url_small;
        private string? _title;
        private string? _title_english;
        private string? _title_japanese;
        private string? _type;
        private int? _episodes;
        private string? _status;
        private string? _duration;
        private string? _rating;
        private float? _score;
        private int? _scored_by;
        private string? _synopsis;
        private int? _year;
        private string? _season;
        private int? rank;
        private int? popularity;
        private List<AnimeGenreModel>? genres;
        private ulong? members;



        public ulong MalId { get => _mal_id; }
        public string? Url { get => _url; set => _url = value; }
        public string? ImageUrl { get => _image_url; set => _image_url = value; }
        public string? Title { get => _title; set => _title = value; }
        public string? TitleEnglish { get => _title_english; set => _title_english = value; }
        public string? TitleJapanese { get => _title_japanese; set => _title_japanese = value; }
        public string? Type { get => _type; set => _type = value; }
        public int? Episodes { get => _episodes; }
        public string? Status { get => _status; set => _status = value; }
        public string? Duration { get => _duration; set => _duration = value; }
        public string? Rating { get => _rating; set => _rating = value; }
        public float? Score { get => _score; set => _score = value; }
        public int? ScoredBy { get => _scored_by; set => _scored_by = value; }
        public string? Synopsis { get => _synopsis; set => _synopsis = value; }
        public int? Year { get => _year; set => _year = value; }
        public string? Season { get => _season; set => _season = value; }
        public string? ImageUrlSmall { get => _image_url_small; set => _image_url_small = value; }
        public int? Rank { get => rank; set => rank = value; }
        public int? Popularity { get => popularity; set => popularity = value; }
        public ulong? Members { get => members; set => members = value; }
        public List<AnimeGenreModel>? Genres { get => genres; set => genres = value; }  

    }
    public class AnimeGenreModel
    {
        public int MalId { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
    }
}

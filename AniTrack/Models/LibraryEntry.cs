using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Models
{
    public class LibraryEntry
    {
        public LibraryEntry(AnimeModel anime, WatchStatus status)
        {
            _anime = anime;
            Status = status;
            EpisodesInfo = new EpisodesModel(null, new HashSet<int>(), new HashSet<int>(), new HashSet<int>());
        }

        private AnimeModel _anime;
        private WatchStatus _status;
        private int _watched;
        private int score;
        private string? _notes;
        private DateTime? _start_date;
        private DateTime? _end_date;
        private DateTime? _last_watched;

        public EpisodesModel EpisodesInfo { get; set; }

        public WatchStatus Status { get => _status; set => _status = value; }
        public AnimeModel Anime { get => _anime;}
        public int Score { get => score; 
            set {
                if (value < 0)
                {
                    score = 0;
                }
                else if (value > 10)
                {
                    score = 10;
                }
                else
                {
                    score = value;
                }
            } 
        }
        public string? Notes { get => _notes; set => _notes = value; }
        public DateTime? StartDate { get => _start_date; set => _start_date = value; }
        public DateTime? EndDate { get => _end_date; set => _end_date = value; }
        public DateTime? LastWatched { get => _last_watched; set => _last_watched = value; }
        public int Watched { get => _watched; 
            set {
                if (value > Anime.Episodes)
                {
                    _watched = Anime.Episodes ?? 0;
                    return;
                }
                if(value < 0)
                {
                    _watched = 0;
                    return;
                }
                _watched = value;
            }
        }

        public void UpdateAnime(AnimeModel anime)
        {
            _anime = anime;
            if (_watched > anime.Episodes)
            {
                _watched = anime.Episodes ?? 0;
            }
        }

    }
}

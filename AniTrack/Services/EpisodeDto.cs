using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Services
{
    public class EpisodeDto
    {
        public int MalId { get; set; }
        public string? Title { get; set; }
        public bool Filler { get; set; }
        public bool Recap { get; set; }
    }
}

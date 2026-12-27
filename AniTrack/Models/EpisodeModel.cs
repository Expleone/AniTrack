using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Models
{
    public class EpisodeModel
    {
        public int EpisodeNumber { get; set; }
        public string? Title { get; set; }
        public bool IsFiller { get; set; }
        public bool IsRecap { get; set; }
    }
}

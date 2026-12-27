using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Models
{
    public class EpisodesModel
    {
        public int? LastEpisodeNumber { get; }
        public HashSet<int> FillerEpisodes { get;  } = new HashSet<int>();
        public HashSet<int> RecapEpisodes { get; } = new HashSet<int>();
        public HashSet<int> SkippedEpisodes { get; } = new HashSet<int>();

        public EpisodesModel(int? lastEpisodeNumber, HashSet<int> fillerEpisodes, HashSet<int> recapEpisodes, HashSet<int> skippedEpisodes)
        {
            this.LastEpisodeNumber = lastEpisodeNumber;
            this.FillerEpisodes = fillerEpisodes;
            this.RecapEpisodes = recapEpisodes;
            this.SkippedEpisodes = skippedEpisodes;  
        }
    }
}

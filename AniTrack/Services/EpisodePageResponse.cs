using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Services
{
    public class EpisodePageResponse
    {
        public PaginationDto Pagination { get; set; } = new PaginationDto();
        public List<EpisodeDto> Data { get; set; } = new List<EpisodeDto>();
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Services
{
    public class AnimeSearchResponse
    {
        public PaginationDto Pagination { get; set; } = new PaginationDto();
        public List<AnimeDto> Data { get; set; } = new List<AnimeDto>();
    }
}

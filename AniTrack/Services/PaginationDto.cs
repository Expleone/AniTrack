using System;
using System.Collections.Generic;
using System.Text;

namespace AniTrack.Services
{
    public class PaginationDto
    {
        public int LastVisiblePage { get; set; }
        public bool HasNextPage { get; set; }
        public int CurrentPage { get; set; }
        public ItemsPagination? Items { get; set; }
        
    }
    public class ItemsPagination
    {
        public int Count { get; set; }
        public int Total { get; set; }
        public int PerPage { get; set; }
    }
}

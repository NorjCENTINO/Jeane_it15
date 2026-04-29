using System;
using System.Collections.Generic;

namespace Safe_Final_Project.Models
{
    public class StaffRequestsViewModel
    {
        public List<ResourceRequest> Requests { get; set; } = new();

        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalRecords { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}

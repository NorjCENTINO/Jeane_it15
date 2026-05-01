using System;
using System.ComponentModel.DataAnnotations;

namespace Safe_Final_Project.Models
{
    public class ReportRecord
    {
        public int Id { get; set; }

        [Required]
        public string ReportType { get; set; } = string.Empty;

        [Required]
        public string ReportTitle { get; set; } = string.Empty;

        public string GeneratedBy { get; set; } = string.Empty;

        public DateTime DateGenerated { get; set; } = DateTime.Now;

        public string FiltersUsed { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? BranchId { get; set; }
        public virtual Branch? Branch { get; set; }
    }
}

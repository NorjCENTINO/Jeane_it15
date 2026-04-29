using System;
using System.ComponentModel.DataAnnotations;

namespace Safe_Final_Project.Models
{
    public class IncidentReport
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Incident Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        public DateTime IncidentDate { get; set; } = DateTime.Now;

        [Required]
        public string Severity { get; set; } = "Low"; // Low, Medium, High, Critical

        public string Status { get; set; } = "Reported"; // Reported, Under Investigation, Resolved, Closed

        public DateTime ReportedDate { get; set; } = DateTime.Now;

        public string? ReportedBy { get; set; }

        public int? BranchId { get; set; }
        public virtual Branch? Branch { get; set; }
    }
}

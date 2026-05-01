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
        public string IncidentType { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        public DateTime DateReported { get; set; } = DateTime.Now;

        [Required]
        public string PriorityLevel { get; set; } = "Low"; // Low, Medium, High, Critical

        public string Status { get; set; } = "Reported"; // Reported, Under Investigation, In Progress, Resolved, Closed

        public string ActionTaken { get; set; } = string.Empty;

        public string? ReportedBy { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? BranchId { get; set; }
        public virtual Branch? Branch { get; set; }
    }
}

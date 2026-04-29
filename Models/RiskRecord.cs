using System;
using System.ComponentModel.DataAnnotations;

namespace Safe_Final_Project.Models
{
    public class RiskRecord
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Risk Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Level { get; set; } = "Low"; // Low, Medium, High, Critical

        public string Status { get; set; } = "Active"; // Active, Mitigated, Resolved

        public DateTime LastAssessment { get; set; } = DateTime.Now;

        public DateTime? NextAssessment { get; set; }

        public string MitigationPlan { get; set; } = string.Empty;

        public int? BranchId { get; set; }
        public virtual Branch? Branch { get; set; }
    }
}

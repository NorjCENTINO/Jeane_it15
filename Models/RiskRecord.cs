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
        public string Category { get; set; } = "General";

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(1, 5)]
        public int Likelihood { get; set; } = 1;

        [Required]
        [Range(1, 5)]
        public int Impact { get; set; } = 1;

        public int RiskScore => Likelihood * Impact;

        public string Level 
        {
            get
            {
                var score = RiskScore;
                if (score >= 17) return "Critical";
                if (score >= 10) return "High";
                if (score >= 5) return "Medium";
                return "Low";
            }
            set {} 
        }

        public string Status { get; set; } = "Active"; // Active, Mitigated, Resolved

        public DateTime DateIdentified { get; set; } = DateTime.Now;

        public string? CreatedBy { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? BranchId { get; set; }
        public virtual Branch? Branch { get; set; }
    }
}

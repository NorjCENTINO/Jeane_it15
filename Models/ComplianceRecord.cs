using System;
using System.ComponentModel.DataAnnotations;

namespace Safe_Final_Project.Models
{
    public class ComplianceRecord
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Compliance Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Compliant"; // Compliant, Non-Compliant, Under Review

        public DateTime NextAuditDate { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public int? BranchId { get; set; }
        public virtual Branch? Branch { get; set; }
    }
}

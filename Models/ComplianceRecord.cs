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
        public string RequirementType { get; set; } = string.Empty;

        public string AssignedTo { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Pending"; // Compliant, Non-Compliant, Pending, Under Review

        public DateTime DueDate { get; set; } = DateTime.Now;

        public string Remarks { get; set; } = string.Empty;

        public string? CreatedBy { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? BranchId { get; set; }
        public virtual Branch? Branch { get; set; }
    }
}

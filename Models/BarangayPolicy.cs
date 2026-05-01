using System;
using System.ComponentModel.DataAnnotations;

namespace Safe_Final_Project.Models
{
    public class BarangayPolicy
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Policy Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = "General"; // Ordinance, Resolution, Executive Order, etc.

        [Required]
        public string Description { get; set; } = string.Empty;

        public DateTime EffectiveDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Active"; // Active, Archived

        public string? CreatedBy { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int? BranchId { get; set; }
        public virtual Branch? Branch { get; set; }
    }
}

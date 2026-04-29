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
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = "General"; // Ordinance, Resolution, Executive Order, etc.

        public DateTime EffectiveDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? LastModified { get; set; }

        public int? BranchId { get; set; }
        public virtual Branch? Branch { get; set; }
    }
}

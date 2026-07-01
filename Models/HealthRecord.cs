using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models
{
    public class HealthRecord
    {
        public int Id { get; set; }

        [Range(50, 250)]
        public double Height { get; set; }

        [Range(20, 300)]
        public double Weight { get; set; }

        [Required]
        [StringLength(5)]
        public string BloodType { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Note { get; set; }

        public DateTime LastUpdate { get; set; } = DateTime.Now;

        public int MemberId { get; set; }

        public Member Member { get; set; } = null!;
    }
}
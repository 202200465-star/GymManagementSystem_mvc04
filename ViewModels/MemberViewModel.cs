using System.ComponentModel.DataAnnotations;
using GymManagementSystem.Models;
using GymManagementSystem.Models.Enums;

namespace GymManagementSystem.ViewModels
{
    public class MemberViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid Egyptian phone number.")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        [StringLength(30)]
        public string BuildingNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Street { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string City { get; set; } = string.Empty;

        public DateTime JoinDate { get; set; }

        public string? Photo { get; set; }

        public HealthRecordViewModel HealthRecord { get; set; } = new();

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }

    public class HealthRecordViewModel
    {
        public int Id { get; set; }

        public int MemberId { get; set; }

        [Range(50, 250)]
        public double Height { get; set; }

        [Range(20, 300)]
        public double Weight { get; set; }

        [Required]
        [StringLength(5)]
        public string BloodType { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Note { get; set; }

        public DateTime LastUpdate { get; set; }
    }
}
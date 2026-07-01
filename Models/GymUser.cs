using GymManagementSystem.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models
{
    public abstract class GymUser
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(11)]
        [RegularExpression(@"^(010|011|012|015)[0-9]{8}$",
            ErrorMessage = "Phone number must be a valid Egyptian phone number.")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        public string BuildingNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Street { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string City { get; set; } = string.Empty;
    }
}
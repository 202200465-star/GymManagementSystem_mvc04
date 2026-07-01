using System.ComponentModel.DataAnnotations;
using GymManagementSystem.Models;
using GymManagementSystem.Models.Enums;

namespace GymManagementSystem.ViewModels
{
    public class TrainerViewModel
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

        [Required]
        public Specialty Specialty { get; set; }

        public DateTime HireDate { get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
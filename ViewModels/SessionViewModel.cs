using System.ComponentModel.DataAnnotations;
using GymManagementSystem.Models;

namespace GymManagementSystem.ViewModels
{
    public class SessionViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(300)]
        public string Description { get; set; } = string.Empty;

        [Range(1, 25)]
        public int Capacity { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a trainer.")]
        public int TrainerId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
        public int CategoryId { get; set; }

        public Trainer? Trainer { get; set; }

        public Category? Category { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
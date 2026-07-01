using GymManagementSystem.Models.Enums;
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;

namespace GymManagementSystem.Models
{
    public class Trainer : GymUser
    {
        [Required]
        public Specialty Specialty { get; set; }

        public DateTime HireDate { get; set; } = DateTime.Now;

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
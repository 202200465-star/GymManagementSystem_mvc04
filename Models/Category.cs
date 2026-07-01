using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;

namespace GymManagementSystem.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string CategoryName { get; set; } = string.Empty;

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
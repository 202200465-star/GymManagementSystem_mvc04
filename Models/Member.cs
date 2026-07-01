using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Models
{
    public class Member : GymUser
    {
        public DateTime JoinDate { get; set; } = DateTime.Now;

        public string? Photo { get; set; }

        public HealthRecord HealthRecord { get; set; } = null!;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    }
}
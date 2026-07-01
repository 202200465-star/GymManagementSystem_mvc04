using GymManagementSystem.Models;

namespace GymManagementSystem.ViewModels
{
    public class MembershipViewModel
    {
        public int Id { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int MemberId { get; set; }

        public int PlanId { get; set; }

        public Member? Member { get; set; }

        public Plan? Plan { get; set; }

        public string Status => EndDate > DateTime.Now ? "Active" : "Expired";
    }
}
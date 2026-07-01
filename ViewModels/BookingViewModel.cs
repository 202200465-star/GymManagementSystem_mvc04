using GymManagementSystem.Models;

namespace GymManagementSystem.ViewModels
{
    public class BookingViewModel
    {
        public int Id { get; set; }

        public DateTime BookingDate { get; set; }

        public bool IsAttended { get; set; }

        public int MemberId { get; set; }

        public int SessionId { get; set; }

        public Member? Member { get; set; }

        public Session? Session { get; set; }
    }
}
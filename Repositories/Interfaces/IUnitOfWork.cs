using GymManagementSystem.Models;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<Member> Members { get; }
        IGenericRepository<Trainer> Trainers { get; }
        IGenericRepository<HealthRecord> HealthRecords { get; }
        IGenericRepository<Plan> Plans { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Session> Sessions { get; }
        IGenericRepository<Booking> Bookings { get; }
        IGenericRepository<Membership> Memberships { get; }

        Task<int> CompleteAsync();
    }
}
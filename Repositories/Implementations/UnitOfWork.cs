using GymManagementSystem.Data;
using GymManagementSystem.Models;
using GymManagementSystem.Repositories.Interfaces;

namespace GymManagementSystem.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IGenericRepository<Member> Members { get; }
        public IGenericRepository<Trainer> Trainers { get; }
        public IGenericRepository<HealthRecord> HealthRecords { get; }
        public IGenericRepository<Plan> Plans { get; }
        public IGenericRepository<Category> Categories { get; }
        public IGenericRepository<Session> Sessions { get; }
        public IGenericRepository<Booking> Bookings { get; }
        public IGenericRepository<Membership> Memberships { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;

            Members = new GenericRepository<Member>(_context);
            Trainers = new GenericRepository<Trainer>(_context);
            HealthRecords = new GenericRepository<HealthRecord>(_context);
            Plans = new GenericRepository<Plan>(_context);
            Categories = new GenericRepository<Category>(_context);
            Sessions = new GenericRepository<Session>(_context);
            Bookings = new GenericRepository<Booking>(_context);
            Memberships = new GenericRepository<Membership>(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
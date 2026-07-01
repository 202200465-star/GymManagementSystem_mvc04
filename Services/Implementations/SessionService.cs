using AutoMapper;
using GymManagementSystem.Data;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services.Implementations
{
    public class SessionService : ISessionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public SessionService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceResult<IEnumerable<SessionViewModel>>> GetAllSessionsAsync()
        {
            var sessions = await _context.Sessions
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .AsNoTracking()
                .ToListAsync();

            var sessionViewModels = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

            return ServiceResult<IEnumerable<SessionViewModel>>.Success(sessionViewModels);
        }

        public async Task<ServiceResult<IEnumerable<SessionViewModel>>> GetUpcomingSessionsAsync()
        {
            var sessions = await _context.Sessions
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Where(s => s.StartDate > DateTime.Now)
                .AsNoTracking()
                .ToListAsync();

            var sessionViewModels = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

            return ServiceResult<IEnumerable<SessionViewModel>>.Success(sessionViewModels);
        }

        public async Task<ServiceResult<IEnumerable<SessionViewModel>>> GetOngoingSessionsAsync()
        {
            var now = DateTime.Now;

            var sessions = await _context.Sessions
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Where(s => s.StartDate <= now && s.EndDate >= now)
                .AsNoTracking()
                .ToListAsync();

            var sessionViewModels = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

            return ServiceResult<IEnumerable<SessionViewModel>>.Success(sessionViewModels);
        }

        public async Task<ServiceResult<SessionViewModel>> GetSessionByIdAsync(int id)
        {
            var session = await _context.Sessions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
                return ServiceResult<SessionViewModel>.NotFound("Session not found.");

            var sessionViewModel = _mapper.Map<SessionViewModel>(session);

            return ServiceResult<SessionViewModel>.Success(sessionViewModel);
        }

        public async Task<ServiceResult<SessionViewModel>> GetSessionDetailsAsync(int id)
        {
            var session = await _context.Sessions
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Include(s => s.Bookings)
                .ThenInclude(b => b.Member)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
                return ServiceResult<SessionViewModel>.NotFound("Session not found.");

            var sessionViewModel = _mapper.Map<SessionViewModel>(session);

            return ServiceResult<SessionViewModel>.Success(sessionViewModel);
        }

        public async Task<ServiceResult> CreateSessionAsync(SessionViewModel sessionViewModel)
        {
            var validationResult = await ValidateSessionAsync(sessionViewModel);

            if (!validationResult.IsSuccess)
                return validationResult;

            var session = _mapper.Map<Session>(sessionViewModel);

            await _context.Sessions.AddAsync(session);
            await _context.SaveChangesAsync();

            return ServiceResult.Success("Session created successfully.");
        }

        public async Task<ServiceResult> UpdateSessionAsync(SessionViewModel sessionViewModel)
        {
            var validationResult = await ValidateSessionAsync(sessionViewModel);

            if (!validationResult.IsSuccess)
                return validationResult;

            var existingSession = await _context.Sessions
                .FirstOrDefaultAsync(s => s.Id == sessionViewModel.Id);

            if (existingSession == null)
                return ServiceResult.NotFound("Session not found.");

            _mapper.Map(sessionViewModel, existingSession);

            await _context.SaveChangesAsync();

            return ServiceResult.Success("Session updated successfully.");
        }

        public async Task<ServiceResult> DeleteSessionAsync(int id)
        {
            var session = await _context.Sessions
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
                return ServiceResult.NotFound("Session not found.");

            if (session.StartDate > DateTime.Now)
                return ServiceResult.Failure("Cannot delete this session because it is a future session.");

            _context.Sessions.Remove(session);
            await _context.SaveChangesAsync();

            return ServiceResult.Success("Session deleted successfully.");
        }

        private async Task<ServiceResult> ValidateSessionAsync(SessionViewModel sessionViewModel)
        {
            if (sessionViewModel.Capacity < 1 || sessionViewModel.Capacity > 25)
                return ServiceResult.Validation("Capacity must be between 1 and 25.");

            if (sessionViewModel.EndDate <= sessionViewModel.StartDate)
                return ServiceResult.Validation("End date must be after start date.");

            var trainerExists = await _context.Trainers
                .AnyAsync(t => t.Id == sessionViewModel.TrainerId);

            if (!trainerExists)
                return ServiceResult.Validation("Selected trainer does not exist.");

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == sessionViewModel.CategoryId);

            if (!categoryExists)
                return ServiceResult.Validation("Selected category does not exist.");

            return ServiceResult.Success();
        }
    }
}
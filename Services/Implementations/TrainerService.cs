using AutoMapper;
using GymManagementSystem.Data;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services.Implementations
{
    public class TrainerService : ITrainerService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public TrainerService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ServiceResult<IEnumerable<TrainerViewModel>>> GetAllTrainersAsync()
        {
            var trainers = await _context.Trainers
                .AsNoTracking()
                .ToListAsync();

            var trainerViewModels = _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);

            return ServiceResult<IEnumerable<TrainerViewModel>>.Success(trainerViewModels);
        }

        public async Task<ServiceResult<TrainerViewModel>> GetTrainerByIdAsync(int id)
        {
            var trainer = await _context.Trainers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trainer == null)
                return ServiceResult<TrainerViewModel>.NotFound("Trainer not found.");

            var trainerViewModel = _mapper.Map<TrainerViewModel>(trainer);

            return ServiceResult<TrainerViewModel>.Success(trainerViewModel);
        }

        public async Task<ServiceResult<TrainerViewModel>> GetTrainerDetailsAsync(int id)
        {
            var trainer = await _context.Trainers
                .Include(t => t.Sessions)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trainer == null)
                return ServiceResult<TrainerViewModel>.NotFound("Trainer not found.");

            var trainerViewModel = _mapper.Map<TrainerViewModel>(trainer);

            return ServiceResult<TrainerViewModel>.Success(trainerViewModel);
        }

        public async Task<ServiceResult> CreateTrainerAsync(TrainerViewModel trainerViewModel)
        {
            if (!await IsEmailUniqueAsync(trainerViewModel.Email))
                return ServiceResult.Validation("Email already exists.");

            if (!await IsPhoneUniqueAsync(trainerViewModel.Phone))
                return ServiceResult.Validation("Phone already exists.");

            var trainer = _mapper.Map<Trainer>(trainerViewModel);

            trainer.HireDate = DateTime.Now;

            await _context.Trainers.AddAsync(trainer);
            await _context.SaveChangesAsync();

            return ServiceResult.Success("Trainer created successfully.");
        }

        public async Task<ServiceResult> UpdateTrainerAsync(TrainerViewModel trainerViewModel)
        {
            if (!await IsEmailUniqueAsync(trainerViewModel.Email, trainerViewModel.Id))
                return ServiceResult.Validation("Email already exists.");

            if (!await IsPhoneUniqueAsync(trainerViewModel.Phone, trainerViewModel.Id))
                return ServiceResult.Validation("Phone already exists.");

            var existingTrainer = await _context.Trainers
                .FirstOrDefaultAsync(t => t.Id == trainerViewModel.Id);

            if (existingTrainer == null)
                return ServiceResult.NotFound("Trainer not found.");

            _mapper.Map(trainerViewModel, existingTrainer);

            await _context.SaveChangesAsync();

            return ServiceResult.Success("Trainer updated successfully.");
        }

        public async Task<ServiceResult> DeleteTrainerAsync(int id)
        {
            var trainer = await _context.Trainers
                .Include(t => t.Sessions)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trainer == null)
                return ServiceResult.NotFound("Trainer not found.");

            var hasFutureSessions = trainer.Sessions.Any(s => s.StartDate > DateTime.Now);

            if (hasFutureSessions)
                return ServiceResult.Failure("Cannot delete trainer because trainer has future sessions.");

            _context.Trainers.Remove(trainer);
            await _context.SaveChangesAsync();

            return ServiceResult.Success("Trainer deleted successfully.");
        }

        private async Task<bool> IsEmailUniqueAsync(string email, int? trainerId = null)
        {
            var trainer = await _context.Trainers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Email == email);

            if (trainer == null)
                return true;

            return trainerId.HasValue && trainer.Id == trainerId.Value;
        }

        private async Task<bool> IsPhoneUniqueAsync(string phone, int? trainerId = null)
        {
            var trainer = await _context.Trainers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Phone == phone);

            if (trainer == null)
                return true;

            return trainerId.HasValue && trainer.Id == trainerId.Value;
        }
    }
}
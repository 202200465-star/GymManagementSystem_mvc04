using GymManagementSystem.Helpers;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<ServiceResult<IEnumerable<TrainerViewModel>>> GetAllTrainersAsync();

        Task<ServiceResult<TrainerViewModel>> GetTrainerByIdAsync(int id);

        Task<ServiceResult<TrainerViewModel>> GetTrainerDetailsAsync(int id);

        Task<ServiceResult> CreateTrainerAsync(TrainerViewModel trainerViewModel);

        Task<ServiceResult> UpdateTrainerAsync(TrainerViewModel trainerViewModel);

        Task<ServiceResult> DeleteTrainerAsync(int id);
    }
}
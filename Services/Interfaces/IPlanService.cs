using GymManagementSystem.Helpers;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<ServiceResult<IEnumerable<PlanViewModel>>> GetAllPlansAsync();

        Task<ServiceResult<IEnumerable<PlanViewModel>>> GetActivePlansAsync();

        Task<ServiceResult<PlanViewModel>> GetPlanByIdAsync(int id);

        Task<ServiceResult> CreatePlanAsync(PlanViewModel planViewModel);

        Task<ServiceResult> UpdatePlanAsync(PlanViewModel planViewModel);

        Task<ServiceResult> ActivatePlanAsync(int id);

        Task<ServiceResult> DeactivatePlanAsync(int id);
    }
}
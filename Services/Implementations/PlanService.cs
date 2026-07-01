using AutoMapper;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Implementations
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PlanService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResult<IEnumerable<PlanViewModel>>> GetAllPlansAsync()
        {
            var plans = await _unitOfWork.Plans.GetAllAsync();

            var planViewModels = _mapper.Map<IEnumerable<PlanViewModel>>(plans);

            return ServiceResult<IEnumerable<PlanViewModel>>.Success(planViewModels);
        }

        public async Task<ServiceResult<IEnumerable<PlanViewModel>>> GetActivePlansAsync()
        {
            var plans = await _unitOfWork.Plans.FindAllAsync(p => p.IsActive);

            var planViewModels = _mapper.Map<IEnumerable<PlanViewModel>>(plans);

            return ServiceResult<IEnumerable<PlanViewModel>>.Success(planViewModels);
        }

        public async Task<ServiceResult<PlanViewModel>> GetPlanByIdAsync(int id)
        {
            var plan = await _unitOfWork.Plans.GetByIdAsync(id);

            if (plan == null)
                return ServiceResult<PlanViewModel>.NotFound("Plan not found.");

            var planViewModel = _mapper.Map<PlanViewModel>(plan);

            return ServiceResult<PlanViewModel>.Success(planViewModel);
        }

        public async Task<ServiceResult> CreatePlanAsync(PlanViewModel planViewModel)
        {
            if (planViewModel.DurationDays < 1 || planViewModel.DurationDays > 365)
                return ServiceResult.Validation("Duration days must be between 1 and 365.");

            if (planViewModel.Price < 0)
                return ServiceResult.Validation("Price cannot be negative.");

            var plan = _mapper.Map<Plan>(planViewModel);

            plan.IsActive = true;

            await _unitOfWork.Plans.AddAsync(plan);
            await _unitOfWork.CompleteAsync();

            return ServiceResult.Success("Plan created successfully.");
        }

        public async Task<ServiceResult> UpdatePlanAsync(PlanViewModel planViewModel)
        {
            var existingPlan = await _unitOfWork.Plans.GetByIdAsync(planViewModel.Id);

            if (existingPlan == null)
                return ServiceResult.NotFound("Plan not found.");

            var activeMemberships = await _unitOfWork.Memberships.FindAllAsync(
                m => m.PlanId == planViewModel.Id && m.EndDate > DateTime.Now
            );

            if (activeMemberships.Any())
                return ServiceResult.Failure("Cannot update this plan because it has active memberships.");

            if (planViewModel.DurationDays < 1 || planViewModel.DurationDays > 365)
                return ServiceResult.Validation("Duration days must be between 1 and 365.");

            if (planViewModel.Price < 0)
                return ServiceResult.Validation("Price cannot be negative.");

            _mapper.Map(planViewModel, existingPlan);

            _unitOfWork.Plans.Update(existingPlan);
            await _unitOfWork.CompleteAsync();

            return ServiceResult.Success("Plan updated successfully.");
        }

        public async Task<ServiceResult> ActivatePlanAsync(int id)
        {
            var plan = await _unitOfWork.Plans.GetByIdAsync(id);

            if (plan == null)
                return ServiceResult.NotFound("Plan not found.");

            plan.IsActive = true;

            _unitOfWork.Plans.Update(plan);
            await _unitOfWork.CompleteAsync();

            return ServiceResult.Success("Plan activated successfully.");
        }

        public async Task<ServiceResult> DeactivatePlanAsync(int id)
        {
            var plan = await _unitOfWork.Plans.GetByIdAsync(id);

            if (plan == null)
                return ServiceResult.NotFound("Plan not found.");

            var activeMemberships = await _unitOfWork.Memberships.FindAllAsync(
                m => m.PlanId == id && m.EndDate > DateTime.Now
            );

            if (activeMemberships.Any())
                return ServiceResult.Failure("Cannot deactivate this plan because it has active memberships.");

            plan.IsActive = false;

            _unitOfWork.Plans.Update(plan);
            await _unitOfWork.CompleteAsync();

            return ServiceResult.Success("Plan deactivated successfully.");
        }
    }
}
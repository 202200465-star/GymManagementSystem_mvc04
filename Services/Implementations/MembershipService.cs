using AutoMapper;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Implementations
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MembershipService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResult<IEnumerable<MembershipViewModel>>> GetAllMembershipsAsync()
        {
            var memberships = await _unitOfWork.Memberships.GetAllAsync(
                m => m.Member,
                m => m.Plan
            );

            var membershipViewModels = _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

            return ServiceResult<IEnumerable<MembershipViewModel>>.Success(membershipViewModels);
        }

        public async Task<ServiceResult<MembershipViewModel>> GetMembershipByIdAsync(int id)
        {
            var membership = await _unitOfWork.Memberships.GetByIdAsync(id);

            if (membership == null)
                return ServiceResult<MembershipViewModel>.NotFound("Membership not found.");

            var membershipViewModel = _mapper.Map<MembershipViewModel>(membership);

            return ServiceResult<MembershipViewModel>.Success(membershipViewModel);
        }

        public async Task<ServiceResult> CreateMembershipAsync(int memberId, int planId)
        {
            var member = await _unitOfWork.Members.GetByIdAsync(memberId);

            if (member == null)
                return ServiceResult.NotFound("Member not found.");

            var plan = await _unitOfWork.Plans.GetByIdAsync(planId);

            if (plan == null)
                return ServiceResult.NotFound("Plan not found.");

            if (!plan.IsActive)
                return ServiceResult.Validation("Only active plans can be assigned.");

            var hasActiveMembershipResult = await HasActiveMembershipAsync(memberId);

            if (hasActiveMembershipResult.Data)
                return ServiceResult.Validation("Member already has an active membership.");

            var membership = new Membership
            {
                MemberId = memberId,
                PlanId = planId,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(plan.DurationDays)
            };

            await _unitOfWork.Memberships.AddAsync(membership);
            await _unitOfWork.CompleteAsync();

            return ServiceResult.Success("Membership created successfully.");
        }

        public async Task<ServiceResult> CancelMembershipAsync(int membershipId)
        {
            var membership = await _unitOfWork.Memberships.GetByIdAsync(membershipId);

            if (membership == null)
                return ServiceResult.NotFound("Membership not found.");

            if (membership.EndDate <= DateTime.Now)
                return ServiceResult.Validation("Only active memberships can be cancelled.");

            _unitOfWork.Memberships.Delete(membership);
            await _unitOfWork.CompleteAsync();

            return ServiceResult.Success("Membership cancelled successfully.");
        }

        public async Task<ServiceResult<bool>> HasActiveMembershipAsync(int memberId)
        {
            var memberships = await _unitOfWork.Memberships.FindAllAsync(
                m => m.MemberId == memberId && m.EndDate > DateTime.Now
            );

            return ServiceResult<bool>.Success(memberships.Any());
        }
    }
}
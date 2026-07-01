using GymManagementSystem.Helpers;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<ServiceResult<IEnumerable<MembershipViewModel>>> GetAllMembershipsAsync();

        Task<ServiceResult<MembershipViewModel>> GetMembershipByIdAsync(int id);

        Task<ServiceResult> CreateMembershipAsync(int memberId, int planId);

        Task<ServiceResult> CancelMembershipAsync(int membershipId);

        Task<ServiceResult<bool>> HasActiveMembershipAsync(int memberId);
    }
}
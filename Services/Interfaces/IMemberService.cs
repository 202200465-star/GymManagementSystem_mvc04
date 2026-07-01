using GymManagementSystem.Helpers;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<ServiceResult<IEnumerable<MemberViewModel>>> GetAllMembersAsync();

        Task<ServiceResult<MemberViewModel>> GetMemberByIdAsync(int id);

        Task<ServiceResult<MemberViewModel>> GetMemberDetailsAsync(int id);

        Task<ServiceResult> CreateMemberAsync(MemberViewModel memberViewModel);

        Task<ServiceResult> UpdateMemberAsync(MemberViewModel memberViewModel);

        Task<ServiceResult> DeleteMemberAsync(int id);
    }
}
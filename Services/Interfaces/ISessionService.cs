using GymManagementSystem.Helpers;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ISessionService
    {
        Task<ServiceResult<IEnumerable<SessionViewModel>>> GetAllSessionsAsync();

        Task<ServiceResult<IEnumerable<SessionViewModel>>> GetUpcomingSessionsAsync();

        Task<ServiceResult<IEnumerable<SessionViewModel>>> GetOngoingSessionsAsync();

        Task<ServiceResult<SessionViewModel>> GetSessionByIdAsync(int id);

        Task<ServiceResult<SessionViewModel>> GetSessionDetailsAsync(int id);

        Task<ServiceResult> CreateSessionAsync(SessionViewModel sessionViewModel);

        Task<ServiceResult> UpdateSessionAsync(SessionViewModel sessionViewModel);

        Task<ServiceResult> DeleteSessionAsync(int id);
    }
}
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.UserProfiles;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IUserProfileService
    {
        Task<ServiceResult<UserProfileDto>> GetProfileByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<ServiceResult<UserProfileDto>> UpsertProfileAsync(int userId, UpdateUserProfileDto dto, CancellationToken cancellationToken = default);
    }
}
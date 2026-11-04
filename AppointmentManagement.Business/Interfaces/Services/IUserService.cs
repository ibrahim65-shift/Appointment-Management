using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Users;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IUserService
    {
        //========================
        // Read Operations
        //========================
        Task<ServiceResult<UserDto>> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<UserDto>> GetUserByUserNameAsync(string userName, CancellationToken cancellationToken = default);
        Task<ServiceResult<UserDetailsDto>> GetUserDetailsByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<UserDetailsDto>> GetUserDetailsByUserNameAsync(string userName, CancellationToken cancellationToken = default);
        Task<ServiceResult<PagedResult<UserDetailsDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

        //========================
        // Write Operations
        //========================

        Task<ServiceResult<UserDto>> CreateUserAsync(CreateUserDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> UpdateUserRoleAsync(int targetUserId, int newRoleId, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> ToggleUserActiveStatusAsync(int targetUserId, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> ChangePasswordAsync(ChangePasswordDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> ForgetPasswordAsync(string identifier, enRecoveryType recoveryType, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken = default);
    }
}
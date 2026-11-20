
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Auth;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto loginRequestDto, CancellationToken cancellation = default);
        Task<ServiceResult<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequestDto, CancellationToken cancellation = default);
        Task<ServiceResult<bool>> LogoutAsync(LogoutRequestDto dto, CancellationToken cancellation = default);
    }
}

using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Registration;
using AppointmentManagement.Business.DTOs.Users;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IUserRegistrationService
    {
        Task<ServiceResult<UserDto>> RegisterNewUserAsync(RegisterUserDto dto, CancellationToken cancellationToken = default);
    }
}

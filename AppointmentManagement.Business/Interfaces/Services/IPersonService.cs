using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.People;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface IPersonService
    {
        // ================================
        // Read Operations
        // ================================
        Task<ServiceResult<PersonDto>> GetPersonByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<PersonDetailsDto>> GetPersonDetailsByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<PersonDetailsDto>> GetPersonDetailsByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<ServiceResult<PersonDetailsDto>> GetPersonDetailsByMobilePhoneAsync(string mobilePhone, CancellationToken cancellationToken = default);
        Task<ServiceResult<PagedResult<PersonDetailsDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

        // ================================
        // Write Operations
        // ================================

        Task<ServiceResult<PersonDto>> CreatePersonAsync(CreatePersonDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> UpdatePersonAsync(int id, UpdatePersonDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> DeletePersonAsync(int id, CancellationToken cancellationToken = default);

        // ================================
        // Change Email Operations
        // ================================

        Task<ServiceResult<bool>> RequestEmailChangeAsync(int personId, UpdateEmailDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> VerifyAndConfirmEmailChangeAsync(int personId, string verificationCode, CancellationToken cancellationToken = default);

        // ================================
        // Change Mobile Phone Operations
        // ================================

        Task<ServiceResult<bool>> RequestMobilePhoneChangeAsync(int personId, UpdateMobilePhoneDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> VerifyAndConfirmMobilePhoneChangeAsync(int personId, string verificationCode, CancellationToken cancellationToken = default);
    }
}
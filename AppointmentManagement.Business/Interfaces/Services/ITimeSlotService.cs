using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.TimeSlots;

namespace AppointmentManagement.Business.Interfaces.Services
{
    public interface ITimeSlotService
    {
        //=====================
        // Read Operations
        //=====================
        Task<ServiceResult<TimeSlotDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<PagedResult<TimeSlotDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
        Task<ServiceResult<IEnumerable<TimeSlotDto>>> GetByEmployeeAndDateAsync(int employeeId, DateOnly date, CancellationToken cancellationToken = default);
        //=====================
        // Write Operations
        //=====================
        Task<ServiceResult<TimeSlotDto>> CreateAsync(CreateTimeSlotDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> UpdateAsync(int timeSlotId, UpdateTimeSlotDto dto, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> ToggleAvailabilityAsync(int timeSlotId, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> DeleteAsync(int timeSlotId, CancellationToken cancellationToken = default);
    }
}
using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.EmployeeServices;
using AppointmentManagement.Business.DTOs.Services;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentManagement.Business.Services.EmployeeServices
{
    public class EmployeeServiceAssignmentService : IEmployeeServiceAssignmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<EmployeeServiceAssignmentService> _logger;
        private readonly EmployeeServiceValidator _validator;

        public EmployeeServiceAssignmentService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser,
            ILogger<EmployeeServiceAssignmentService> logger,
            EmployeeServiceValidator validator)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _logger = logger;
            _validator = validator;
        }

        public async Task<ServiceResult<IEnumerable<ServiceDto>>> GetServicesByEmployeeIdAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            if (employeeId <= 0)
                return ServiceResult<IEnumerable<ServiceDto>>.ValidationError("InvalidEmployeeId");

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<IEnumerable<ServiceDto>>.Unauthorized("UserNotAuthenticated");

            var employeeExists = await _unitOfWork.Employees.ExistsAsync(e => e.EmployeeId == employeeId, cancellationToken);
            if (!employeeExists)
                return ServiceResult<IEnumerable<ServiceDto>>.NotFound("EmployeeNotFound");

            var services = await _unitOfWork.EmployeeServices.GetProjectedListAsync(
                es => es.EmployeeId == employeeId,
                es => new ServiceDto
                {
                    ServiceId = es.Service.ServiceId,
                    ServiceName = es.Service.ServiceName,
                    EstimatedDurationMinutes = es.Service.EstimatedDurationMinutes,
                    Price = es.Service.Price,
                    Description = es.Service.Description,
                    IsActive = es.Service.IsActive
                },
                cancellationToken
            );

            return ServiceResult<IEnumerable<ServiceDto>>.Ok(services ?? new List<ServiceDto>());
        }
        public async Task<ServiceResult<IEnumerable<EmployeeServiceDto>>> GetEmployeesByServiceIdAsync(int serviceId, CancellationToken cancellationToken = default)
        {
            if (serviceId <= 0)
                return ServiceResult<IEnumerable<EmployeeServiceDto>>.ValidationError("InvalidServiceId");

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<IEnumerable<EmployeeServiceDto>>.Unauthorized("UserNotAuthenticated");

            var serviceExists = await _unitOfWork.Services.ExistsAsync(s => s.ServiceId == serviceId, cancellationToken);
            if (!serviceExists)
                return ServiceResult<IEnumerable<EmployeeServiceDto>>.NotFound("ServiceNotFound");

            var employeesAsServices = await _unitOfWork.EmployeeServices.GetProjectedListAsync(
                es => es.ServiceId == serviceId,
                EmployeeServiceProjection,
                cancellationToken
            );

            return ServiceResult<IEnumerable<EmployeeServiceDto>>.Ok(employeesAsServices ?? new List<EmployeeServiceDto>());
        }
        public async Task<ServiceResult<PagedResult<EmployeeServiceDetailsDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PagedResult<EmployeeServiceDetailsDto>>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PagedResult<EmployeeServiceDetailsDto>>.Forbidden("NotAllowed");

            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = (pageSize <= 0 || pageSize > 100) ? 20 : pageSize;

            var result = await _unitOfWork.EmployeeServices.GetPageAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                orderBy: u => u.ServiceId,
                selector: EmployeeServiceDetailsProjection,
                predicate: null,
                descending: true,
                cancellationToken
            );

            return ServiceResult<PagedResult<EmployeeServiceDetailsDto>>.Ok(result);
        }
        public async Task<ServiceResult<bool>> AssignServiceToEmployeeAsync(AssignServiceToEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateAssignment(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var employee = await _unitOfWork.Employees.GetByIdAsync(dto.EmployeeID, cancellationToken);
            if (employee is null || employee.IsDeleted)
                return ServiceResult<bool>.NotFound("EmployeeNotFound");

            var service = await _unitOfWork.Services.GetByIdAsync(dto.ServiceID, cancellationToken);
            if (service is null || service.IsDeleted)
                return ServiceResult<bool>.NotFound("ServiceNotFound");

            bool alreadyAssigned = await _unitOfWork.EmployeeServices.ExistsAsync(
                es => es.EmployeeId == dto.EmployeeID && es.ServiceId == dto.ServiceID,
                cancellationToken);

            if (alreadyAssigned)
                return ServiceResult<bool>.BusinessRule("ServiceAlreadyAssignedToEmployee");

            var entity = new EmployeeService
            {
                EmployeeId = dto.EmployeeID,
                ServiceId = dto.ServiceID
            };

            await _unitOfWork.EmployeeServices.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Service ID: {ServiceId} successfully assigned to Employee ID: {EmployeeId} by User: {UserId}",
                dto.ServiceID, dto.EmployeeID, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> RemoveServiceFromEmployeeAsync(int employeeId, int serviceId, CancellationToken cancellationToken = default)
        {
            if (employeeId <= 0 || serviceId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidParameters");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var assignment = await _unitOfWork.EmployeeServices.GetByAsync(
                es => es.EmployeeId == employeeId && es.ServiceId == serviceId,
                asNoTracking: false, 
                cancellationToken);

            if (assignment is null)
                return ServiceResult<bool>.NotFound("EmployeeServiceAssignmentNotFound");

            _unitOfWork.EmployeeServices.Remove(assignment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Service ID: {ServiceId} removed from Employee ID: {EmployeeId} by User: {UserId}",
                serviceId, employeeId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }

        // =====================
        // Projections
        // =====================

        private static readonly Expression<Func<EmployeeService, EmployeeServiceDto>> EmployeeServiceProjection = u => new EmployeeServiceDto
        {
            EmployeeName = Util.FormatFullName(u.Employee.Person.FirstName, u.Employee.Person.SecondName, u.Employee.Person.ThirdName, u.Employee.Person.LastName),
            Email = u.Employee.Person.Email,
            MobilePhone = u.Employee.Person.MobilePhone
        };

        private static readonly Expression<Func<EmployeeService, EmployeeServiceDetailsDto>> EmployeeServiceDetailsProjection = u => new EmployeeServiceDetailsDto
        {
            EmployeeID = u.EmployeeId,
            EmployeeName = Util.FormatFullName(u.Employee.Person.FirstName, u.Employee.Person.SecondName, u.Employee.Person.ThirdName, u.Employee.Person.LastName),
            ServiceID = u.ServiceId,
            ServiceName = u.Service.ServiceName,
            Price = u.Service.Price,
            EstimatedDurationMinutes = u.Service.EstimatedDurationMinutes
        };
    }
}
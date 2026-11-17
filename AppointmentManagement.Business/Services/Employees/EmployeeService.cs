using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Employees;
using AppointmentManagement.Business.Interfaces.Auth;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Business.Services.Users;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentManagement.Business.Services.Employees
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<EmployeeService> _logger;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUserService _userService;

        private readonly EmployeeValidator _validator;

        public EmployeeService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUser,
            ILogger<EmployeeService> logger,
            IPasswordHasher passwordHasher,
            IUserService userService,
            EmployeeValidator validator)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _logger = logger;
            _passwordHasher = passwordHasher;
            _userService = userService;
            _validator = validator;
        }

        // ================================
        // Read Operations
        // ================================

        public async Task<ServiceResult<EmployeeDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<EmployeeDto>.ValidationError("InvalidEmployeeId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<EmployeeDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
            {
                int? personId = await _unitOfWork.Employees.GetProjectedAsync(e => e.EmployeeId == id, e => e.PersonId, cancellationToken);
                if (!personId.HasValue)
                    return ServiceResult<EmployeeDto>.NotFound("EmployeeNotFound");

                bool isOwner = await _unitOfWork.Users.ExistsAsync(u => u.UserId == currentUserId && u.PersonId == personId);
                if (!isOwner)
                    return ServiceResult<EmployeeDto>.Forbidden("NotAllowed");
            }

            var employee = await _unitOfWork.Employees.GetProjectedAsync(e => e.EmployeeId == id, EmployeeProjection, cancellationToken);
            if (employee is null)
                return ServiceResult<EmployeeDto>.NotFound("EmployeeNotFound");

            return ServiceResult<EmployeeDto>.Ok(employee);
        }
        public async Task<ServiceResult<EmployeeDetailsDto>> GetDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<EmployeeDetailsDto>.ValidationError("InvalidEmployeeId");

            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<EmployeeDetailsDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<EmployeeDetailsDto>.Forbidden("NotAllowed");

            var employee = await _unitOfWork.Employees.GetProjectedAsync(e => e.EmployeeId == id, EmployeeDetailsProjection, cancellationToken);
            if (employee is null)
                return ServiceResult<EmployeeDetailsDto>.NotFound("EmployeeNotFound");

            return ServiceResult<EmployeeDetailsDto>.Ok(employee);
        }
        public async Task<ServiceResult<PagedResult<EmployeeDetailsDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PagedResult<EmployeeDetailsDto>>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PagedResult<EmployeeDetailsDto>>.Forbidden("NotAllowed");

            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = (pageSize <= 0 || pageSize > 100) ? 20 : pageSize;

            var result = await _unitOfWork.Employees.GetPageAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                orderBy: p => p.PersonId,
                selector: EmployeeDetailsProjection,
                predicate: null,
                descending: true,
                cancellationToken
            );

            return ServiceResult<PagedResult<EmployeeDetailsDto>>.Ok(result);
        }

        // ================================
        // Write Operations
        // ================================

        public async Task<ServiceResult<EmployeeDto>> CreateAsync(CreateEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateCreate(dto);
            if (!validation.IsValid)
                return ServiceResult<EmployeeDto>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<EmployeeDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<EmployeeDto>.Forbidden("NotAllowed");

            var person = await _unitOfWork.People.GetByIdAsync(dto.PersonId, cancellationToken);
            if (person is null)
                return ServiceResult<EmployeeDto>.NotFound("PersonNotFound");

            if (await _unitOfWork.Employees.ExistsAsync(e => e.PersonId == dto.PersonId, cancellationToken))
                return ServiceResult<EmployeeDto>.BusinessRule("PersonAlreadyEmployee");

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var userEntity = await _unitOfWork.Users.GetAsync(u => u.PersonId == dto.PersonId, cancellationToken);

                if (userEntity is not null)
                {
                    if (userEntity.RoleId == (int)enRole.Customer)
                    {
                        userEntity.RoleId = (int)enRole.Employee;
                        userEntity.EditedDate = DateTime.UtcNow;
                        userEntity.EditedByUserId = currentUserId;

                        _unitOfWork.Users.Update(userEntity);
                        await _unitOfWork.SaveChangesAsync(cancellationToken);
                    }
                }
                else
                {
                    string defaultUserName = !string.IsNullOrWhiteSpace(person.Email)
                        ? person.Email.Split('@')[0] + "_" + Guid.NewGuid().ToString("N")[..4]
                        : "emp_" + dto.PersonId;

                    var newUser = new User
                    {
                        PersonId = dto.PersonId,
                        UserName = defaultUserName,
                        PasswordHash = _passwordHasher.HashPassword(Guid.NewGuid().ToString()),
                        RoleId = (int)enRole.Employee,
                        IsActive = true,
                        IsDeleted = false,
                        CreatedDate = DateTime.UtcNow,
                        CreatedByUserId = currentUserId
                    };

                    await _unitOfWork.Users.AddAsync(newUser, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }

                var entity = new Employee
                {
                    PersonId = dto.PersonId,
                    Salary = dto.Salary,
                    HireDate = dto.HireDate,
                    IsActive = dto.IsActive,
                    IsDeleted = false,
                    CreatedDate = DateTime.UtcNow,
                    CreatedByUserId = currentUserId
                };

                await _unitOfWork.Employees.AddAsync(entity, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation("Employee created successfully (and User account handled). EmployeeId: {EmployeeId}, PersonId: {PersonId} by User: {UserId}",
                    entity.EmployeeId, entity.PersonId, currentUserId);


                if (userEntity is null)
                {
                    try
                    {
                        await _userService.ForgetPasswordAsync(person.Email, enRecoveryType.Email, cancellationToken);

                        _logger.LogInformation("Welcome email and password setup instructions sent to {Email} for PersonId: {PersonId}",
                            person.Email, dto.PersonId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Employee created successfully, but failed to send welcome email to {Email} for PersonId: {PersonId}",
                            person.Email, dto.PersonId);
                    }
                }

                var createdDto = await _unitOfWork.Employees.GetProjectedAsync(e => e.EmployeeId == entity.EmployeeId, EmployeeProjection, cancellationToken);

                return ServiceResult<EmployeeDto>.Created(createdDto!);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "An error occurred while creating employee for PersonId: {PersonId}", dto.PersonId);
                return ServiceResult<EmployeeDto>.Failure("CreateEmployeeFailed");
            }
        }
        public async Task<ServiceResult<bool>> UpdateAsync(int employeeId, UpdateEmployeeDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (employeeId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidEmployeeId");

            var validation = _validator.ValidateUpdate(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var employeeEntity = await _unitOfWork.Employees.GetByIdAsync(employeeId, cancellationToken);
            if (employeeEntity is null)
                return ServiceResult<bool>.NotFound("EmployeeNotFound");

            employeeEntity.Salary = dto.Salary;
            employeeEntity.IsActive = dto.IsActive;
            employeeEntity.EditedDate = DateTime.UtcNow;
            employeeEntity.EditedByUserId = currentUserId;

            _unitOfWork.Employees.Update(employeeEntity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Employee updated successfully. EmployeeId: {EmployeeId} by User: {UserId}", employeeId, currentUserId);

            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> DeleteAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            if (employeeId <= 0)
                return ServiceResult<bool>.ValidationError("InvalidEmployeeId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            var employeeEntity = await _unitOfWork.Employees.GetByIdAsync(employeeId, cancellationToken);
            if (employeeEntity is null)
                return ServiceResult<bool>.NotFound("EmployeeNotFound");

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                employeeEntity.IsActive = false;
                employeeEntity.IsDeleted = true;
                employeeEntity.EditedDate = DateTime.UtcNow;
                employeeEntity.EditedByUserId = currentUserId;
                _unitOfWork.Employees.Update(employeeEntity);

                var userEntity = await _unitOfWork.Users.GetByAsync(u => u.PersonId == employeeEntity.PersonId,false, cancellationToken);
                if (userEntity is not null)
                {
                    userEntity.IsActive = false;
                    userEntity.IsDeleted = true;
                    userEntity.EditedDate = DateTime.UtcNow;
                    userEntity.EditedByUserId = currentUserId;

                    _unitOfWork.Users.Update(userEntity);
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation("Employee soft-deleted and associated user deactivated successfully. EmployeeId: {EmployeeId}, PersonId: {PersonId} by User: {UserId}",
                    employeeId, employeeEntity.PersonId, currentUserId);

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "An error occurred while deleting employee with ID: {EmployeeId}", employeeId);
                return ServiceResult<bool>.Failure("DeleteEmployeeFailed");
            }
        }
        // ================================
        // Helpers
        // ================================

        private static readonly Expression<Func<Employee, EmployeeDto>> EmployeeProjection = e => new EmployeeDto
        {
            EmployeeId = e.EmployeeId,
            FullName = (e.Person.FirstName ?? "") + " " + (e.Person.SecondName ?? "") + " " + (e.Person.ThirdName != null ? e.Person.ThirdName + " " : "") + (e.Person.LastName ?? ""),
            Email = e.Person.Email,
            MobilePhone = e.Person.MobilePhone,
            Salary = e.Salary,
            HireDate = e.HireDate
        };

        private static readonly Expression<Func<Employee, EmployeeDetailsDto>> EmployeeDetailsProjection = e => new EmployeeDetailsDto
        {
            EmployeeId = e.EmployeeId,
            PersonId = e.PersonId,
            FullName = (e.Person.FirstName ?? "") + " " + (e.Person.SecondName ?? "") + " " + (e.Person.ThirdName != null ? e.Person.ThirdName + " " : "") + (e.Person.LastName ?? ""),
            Email = e.Person.Email,
            MobilePhone = e.Person.MobilePhone,
            Salary = e.Salary,
            HireDate = e.HireDate,
            IsActive = e.IsActive,
            CreatedDate = e.CreatedDate,
            CreatedByUserId = e.CreatedByUserId,
            EditedDate = e.EditedDate,
            EditedByUserId = e.EditedByUserId
        };
    }
}
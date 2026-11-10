using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Pagination;
using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.People;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;

namespace AppointmentManagement.Business.Services.People
{
    public class PersonService : IPersonService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PersonService> _logger;
        private readonly ICurrentUserService _currentUser;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly PersonValidator _validator;
        private const int MaxOtpAttempts = 3;

        public PersonService(
            IUnitOfWork unitOfWork,
            ILogger<PersonService> serviceLogger,
            ICurrentUserService currentUser,
            IEmailService emailService,
            ISmsService smsService,
            PersonValidator validator)
        {
            _unitOfWork = unitOfWork;
            _logger = serviceLogger;
            _currentUser = currentUser;
            _emailService = emailService;
            _smsService = smsService;
            _validator = validator;
        }

        // ================================
        // Read Operations
        // ================================

        public async Task<ServiceResult<PersonDto>> GetPersonByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
                return ServiceResult<PersonDto>.ValidationError("InvalidPersonId");

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<PersonDto>.Unauthorized("UserNotAuthenticated");

            // التحقق من الملكية بناءً على هيكل قاعدة البيانات (Users -> PersonID)
            if (!_currentUser.HasAdminOrEmployeeRole())
            {
                bool isOwner = await _unitOfWork.Users.ExistsAsync(u => u.UserId == currentUserId && u.PersonId == id, cancellationToken);
                if (!isOwner)
                    return ServiceResult<PersonDto>.Forbidden("NotAllowed");
            }

            var result = await _unitOfWork.People.GetProjectedAsync(p => p.PersonId == id, PersonProjection, cancellationToken);

            if (result is null)
                return ServiceResult<PersonDto>.NotFound("PersonNotFound");

            return ServiceResult<PersonDto>.Ok(result);
        }
        public async Task<ServiceResult<PersonDetailsDto>> GetPersonDetailsByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PersonDetailsDto>.Unauthorized("UserNotAuthenticated");

            if (id <= 0)
                return ServiceResult<PersonDetailsDto>.ValidationError("InvalidPersonId");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PersonDetailsDto>.Forbidden("NotAllowed");

            var result = await _unitOfWork.People.GetProjectedAsync(p => p.PersonId == id, PersonDetailsProjection, cancellationToken);

            if (result is null)
                return ServiceResult<PersonDetailsDto>.NotFound("PersonNotFound");

            return ServiceResult<PersonDetailsDto>.Ok(result);
        }
        public async Task<ServiceResult<PersonDetailsDto>> GetPersonDetailsByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PersonDetailsDto>.Unauthorized("UserNotAuthenticated");

            if (string.IsNullOrWhiteSpace(email))
                return ServiceResult<PersonDetailsDto>.ValidationError("EmailRequired");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PersonDetailsDto>.Forbidden("NotAllowed");

            var result = await _unitOfWork.People.GetProjectedAsync(p => p.Email == email, PersonDetailsProjection, cancellationToken);

            if (result is null)
                return ServiceResult<PersonDetailsDto>.NotFound("PersonNotFound");

            return ServiceResult<PersonDetailsDto>.Ok(result);
        }
        public async Task<ServiceResult<PersonDetailsDto>> GetPersonDetailsByMobilePhoneAsync(string mobilePhone, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PersonDetailsDto>.Unauthorized("UserNotAuthenticated");

            if (string.IsNullOrWhiteSpace(mobilePhone))
                return ServiceResult<PersonDetailsDto>.ValidationError("MobilePhoneRequired");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PersonDetailsDto>.Forbidden("NotAllowed");

            var result = await _unitOfWork.People.GetProjectedAsync(p => p.MobilePhone == mobilePhone, PersonDetailsProjection, cancellationToken);

            if (result is null)
                return ServiceResult<PersonDetailsDto>.NotFound("PersonNotFound");

            return ServiceResult<PersonDetailsDto>.Ok(result);
        }
        public async Task<ServiceResult<PagedResult<PersonDetailsDto>>> GetPageAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out _))
                return ServiceResult<PagedResult<PersonDetailsDto>>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<PagedResult<PersonDetailsDto>>.Forbidden("NotAllowed");

            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = (pageSize <= 0 || pageSize > 100) ? 20 : pageSize;

            var result = await _unitOfWork.People.GetPageAsync(
                pageNumber: pageNumber,
                pageSize: pageSize,
                orderBy: p => p.PersonId,
                selector: PersonDetailsProjection,
                predicate: null,
                descending: true,
                cancellationToken
            );

            return ServiceResult<PagedResult<PersonDetailsDto>>.Ok(result);
        }

        // ================================
        // Write Operations
        // ================================

        public async Task<ServiceResult<PersonDto>> CreatePersonAsync(CreatePersonDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<PersonDto>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.HasAdminOrEmployeeRole())
                return ServiceResult<PersonDto>.Forbidden("NotAllowed");

            var validation = _validator.ValidateCreatePerson(dto);
            if (!validation.IsValid)
                return ServiceResult<PersonDto>.ValidationFail(validation);


            if (await _unitOfWork.People.ExistsAsync(p => p.Email == dto.Email, cancellationToken))
                return ServiceResult<PersonDto>.BusinessRule("EmailAlreadyExists");

            if (await _unitOfWork.People.ExistsAsync(p => p.MobilePhone == dto.MobilePhone, cancellationToken))
                return ServiceResult<PersonDto>.BusinessRule("MobilePhoneAlreadyExists");

            var person = new Person
            {
                FirstName = dto.FirstName,
                SecondName = dto.SecondName,
                ThirdName = dto.ThirdName,
                LastName = dto.LastName,
                Email = dto.Email,
                MobilePhone = dto.MobilePhone,
                CreatedDate = DateTime.UtcNow,
                CreatedByUserId = currentUserId
            };

            await _unitOfWork.People.AddAsync(person, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Person successfully created. PersonId: {PersonId}", person.PersonId);

            var resultDto = new PersonDto
            {
                PersonId = person.PersonId,
                FullName = Util.FormatFullName(person.FirstName, person.SecondName, person.ThirdName, person.LastName),
                Email = person.Email,
                MobilePhone = person.MobilePhone
            };

            return ServiceResult<PersonDto>.Ok(resultDto);
        }
        public async Task<ServiceResult<bool>> UpdatePersonAsync(int id, UpdatePersonDto dto, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.HasAdminOrEmployeeRole())
                return ServiceResult<bool>.Forbidden("NotAllowed");

            if (id <= 0)
                return ServiceResult<bool>.ValidationError("InvalidPersonId");

            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateUpdatePerson(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            var person = await _unitOfWork.People.GetByIdAsync(id, cancellationToken);
            if (person is null || person.IsDeleted)
                return ServiceResult<bool>.NotFound("PersonNotFound");

            person.FirstName = dto.FirstName;
            person.SecondName = dto.SecondName;
            person.ThirdName = dto.ThirdName;
            person.LastName = dto.LastName;
            person.EditedDate = DateTime.UtcNow;
            person.EditedByUserId = currentUserId;

            _unitOfWork.People.Update(person);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Person successfully updated. PersonId: {PersonId}", id);
            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> DeletePersonAsync(int id, CancellationToken cancellationToken = default)
        {
            if (!_currentUser.TryGetUserId(out int currentUserId))
                return ServiceResult<bool>.Unauthorized("UserNotAuthenticated");

            if (!_currentUser.IsInRole(enRole.Admin))
                return ServiceResult<bool>.Forbidden("NotAllowed");

            if (id <= 0)
                return ServiceResult<bool>.ValidationError("InvalidPersonId");

            var person = await _unitOfWork.People.GetByIdAsync(id, cancellationToken);
            if (person is null || person.IsDeleted)
                return ServiceResult<bool>.NotFound("PersonNotFound");

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                person.IsDeleted = true;
                person.EditedDate = DateTime.UtcNow;
                person.EditedByUserId = currentUserId;
                _unitOfWork.People.Update(person);

                var employee = await _unitOfWork.Employees.GetByAsync(e => e.PersonId == id,false, cancellationToken);
                if (employee is not null && !employee.IsDeleted)
                {
                    employee.IsActive = false;
                    employee.IsDeleted = true;
                    employee.EditedDate = DateTime.UtcNow;
                    employee.EditedByUserId = currentUserId;
                    _unitOfWork.Employees.Update(employee);
                }

                var user = await _unitOfWork.Users.GetByAsync(u => u.PersonId == id,false, cancellationToken);
                if (user is not null)
                {
                    user.IsActive = false;
                    user.IsDeleted = true;
                    user.EditedDate = DateTime.UtcNow;
                    user.EditedByUserId = currentUserId;
                    _unitOfWork.Users.Update(user);

                    var userProfile = await _unitOfWork.UserProfiles.GetByAsync(p=>p.UserId == user.UserId,false, cancellationToken);
                    if (userProfile is not null)
                    {
                        _unitOfWork.UserProfiles.Remove(userProfile); 
                    }
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation("Person and associated Employee/User/Profile records successfully processed. PersonId: {PersonId} by User: {UserId}",
                    id, currentUserId);

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "An error occurred while deleting person with ID: {PersonId}", id);
                return ServiceResult<bool>.Failure("DeletePersonFailed");
            }
        }
        // ================================
        // Change Email Operations (Security OTP Flow)
        // ================================

        public async Task<ServiceResult<bool>> RequestEmailChangeAsync(int personId, UpdateEmailDto dto, CancellationToken cancellationToken = default)
        {
            var (isAuthorized, errorResult) = await TryAuthorizeOwnerOrAdminAsync(personId, cancellationToken);
            if (!isAuthorized)
                return errorResult!;

            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateEmail(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            bool emailExists = await _unitOfWork.People.ExistsAsync(p => p.Email == dto.Email && p.PersonId != personId, cancellationToken);
            if (emailExists)
            {
                return ServiceResult<bool>.BusinessRule("EmailAlreadyExists");
            }

            bool personExists = await _unitOfWork.People.ExistsAsync(p => p.PersonId == personId && !p.IsDeleted, cancellationToken);
            if (!personExists)
                return ServiceResult<bool>.NotFound("PersonNotFound");

            int? userId = await _unitOfWork.Users.GetProjectedAsync(u => u.PersonId == personId, u => u.UserId, cancellationToken);
            if (!userId.HasValue)
                return ServiceResult<bool>.NotFound("UserAccountNotFound");

            var (otpHash, rawOtp) = Util.GenerateOtpHashBytes();

            var changeRequest = new AccountChangeRequest
            {
                UserId = userId.Value, 
                ChangeType = enAccountChangeType.Email,
                NewValue = dto.Email,
                VerificationCodeHash = otpHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(2),
                AttemptCount = 0,
                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.AccountChangeRequests.AddAsync(changeRequest, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            bool isSent = await _emailService.SendEmailAsync(dto.Email, "Verify Email Change", $"Your OTP is: {rawOtp}", cancellationToken);
            if (!isSent)
            {
                _logger.LogWarning("Email OTP generated but failed to send to PersonId: {PersonId}", personId);
            }

            _logger.LogInformation("Email change requested for PersonId: {PersonId}", personId);
            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> VerifyAndConfirmEmailChangeAsync(int personId, string verificationCode, CancellationToken cancellationToken = default)
        {
            var (isAuthorized, errorResult) = await TryAuthorizeOwnerOrAdminAsync(personId, cancellationToken);
            if (!isAuthorized)
                return errorResult!;

            if (string.IsNullOrWhiteSpace(verificationCode))
                return ServiceResult<bool>.ValidationError("InvalidParameters");

            var person = await _unitOfWork.People.GetByIdAsync(personId, cancellationToken);
            if (person is null || person.IsDeleted)
                return ServiceResult<bool>.NotFound("PersonNotFound");

            int? userId = await _unitOfWork.Users.GetProjectedAsync(u => u.PersonId == personId, u => u.UserId, cancellationToken);
            if (!userId.HasValue)
                return ServiceResult<bool>.NotFound("UserAccountNotFound");

            var request = await _unitOfWork.AccountChangeRequests.GetLatestActiveAsync(userId.Value, enAccountChangeType.Email, cancellationToken);
            if (request is null || request.ExpiresAt <= DateTime.UtcNow)
                return ServiceResult<bool>.ValidationError("InvalidOrExpiredToken");

            if (request.AttemptCount >= MaxOtpAttempts)
                return ServiceResult<bool>.ValidationError("TooManyFailedAttempts");

            if (!Util.VerifyOtpHash(verificationCode, request.VerificationCodeHash))
            {
                request.AttemptCount++;
                _unitOfWork.AccountChangeRequests.Update(request);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return ServiceResult<bool>.ValidationError("InvalidVerificationCode");
            }

            _currentUser.TryGetUserId(out int currentUserId);
            person.Email = request.NewValue;
            person.EditedDate = DateTime.UtcNow;
            person.EditedByUserId = currentUserId;

            request.VerifiedAt = DateTime.UtcNow;

            _unitOfWork.People.Update(person);
            _unitOfWork.AccountChangeRequests.Update(request);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Email successfully verified and updated for PersonId: {PersonId}", personId);
            return ServiceResult<bool>.Ok(true);
        }

        // ================================
        // Change Mobile Phone Operations (Security OTP Flow)
        // ================================

        public async Task<ServiceResult<bool>> RequestMobilePhoneChangeAsync(int personId, UpdateMobilePhoneDto dto, CancellationToken cancellationToken = default)
        {
            var (isAuthorized, errorResult) = await TryAuthorizeOwnerOrAdminAsync(personId, cancellationToken);
            if (!isAuthorized)
                return errorResult!;

            ArgumentNullException.ThrowIfNull(dto);

            var validation = _validator.ValidateMobilePhone(dto);
            if (!validation.IsValid)
                return ServiceResult<bool>.ValidationFail(validation);

            bool mobilePhoneExists = await _unitOfWork.People.ExistsAsync(p => p.MobilePhone == dto.MobilePhone && p.PersonId != personId, cancellationToken);
            if (mobilePhoneExists)
            {
                return ServiceResult<bool>.BusinessRule("MobilePhoneAlreadyExists");
            }

            bool personExists = await _unitOfWork.People.ExistsAsync(p => p.PersonId == personId && !p.IsDeleted, cancellationToken);
            if (!personExists)
                return ServiceResult<bool>.NotFound("PersonNotFound");

            int? userId = await _unitOfWork.Users.GetProjectedAsync(u => u.PersonId == personId, u => u.UserId, cancellationToken);
            if (!userId.HasValue)
                return ServiceResult<bool>.NotFound("UserAccountNotFound");

            var (otpHash, rawOtp) = Util.GenerateOtpHashBytes();

            var changeRequest = new AccountChangeRequest
            {
                UserId = userId.Value,
                ChangeType = enAccountChangeType.MobilePhone,
                NewValue = dto.MobilePhone,
                VerificationCodeHash = otpHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(2),
                AttemptCount = 0,
                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.AccountChangeRequests.AddAsync(changeRequest, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            bool isSent = await _smsService.SendSmsAsync(dto.MobilePhone, $"Your verification code is: {rawOtp}", cancellationToken);
            if (!isSent)
            {
                _logger.LogWarning("SMS OTP generated but failed to send to PersonId: {PersonId}", personId);
            }

            _logger.LogInformation("Mobile phone change requested for PersonId: {PersonId}", personId);
            return ServiceResult<bool>.Ok(true);
        }
        public async Task<ServiceResult<bool>> VerifyAndConfirmMobilePhoneChangeAsync(int personId, string verificationCode, CancellationToken cancellationToken = default)
        {
            var (isAuthorized, errorResult) = await TryAuthorizeOwnerOrAdminAsync(personId, cancellationToken);
            if (!isAuthorized)
                return errorResult!;

            if (string.IsNullOrWhiteSpace(verificationCode))
                return ServiceResult<bool>.ValidationError("InvalidParameters");

            var person = await _unitOfWork.People.GetByIdAsync(personId, cancellationToken);
            if (person is null || person.IsDeleted)
                return ServiceResult<bool>.NotFound("PersonNotFound");

            int? userId = await _unitOfWork.Users.GetProjectedAsync(u => u.PersonId == personId, u => u.UserId, cancellationToken);
            if (!userId.HasValue)
                return ServiceResult<bool>.NotFound("UserAccountNotFound");

            var request = await _unitOfWork.AccountChangeRequests.GetLatestActiveAsync(userId.Value, enAccountChangeType.MobilePhone, cancellationToken);
            if (request is null || request.ExpiresAt <= DateTime.UtcNow)
                return ServiceResult<bool>.ValidationError("InvalidOrExpiredToken");

            if (request.AttemptCount >= MaxOtpAttempts)
                return ServiceResult<bool>.ValidationError("TooManyFailedAttempts");

            if (!Util.VerifyOtpHash(verificationCode, request.VerificationCodeHash))
            {
                request.AttemptCount++;
                _unitOfWork.AccountChangeRequests.Update(request);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return ServiceResult<bool>.ValidationError("InvalidVerificationCode");
            }

            _currentUser.TryGetUserId(out int currentUserId);
            person.MobilePhone = request.NewValue;
            person.EditedDate = DateTime.UtcNow;
            person.EditedByUserId = currentUserId;

            request.VerifiedAt = DateTime.UtcNow;

            _unitOfWork.People.Update(person);
            _unitOfWork.AccountChangeRequests.Update(request);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Mobile phone successfully verified and updated for PersonId: {PersonId}", personId);
            return ServiceResult<bool>.Ok(true);
        }

        // ================================
        // Helpers
        // ================================

        private async Task<(bool IsAuthorized, ServiceResult<bool>? ErrorResult)> TryAuthorizeOwnerOrAdminAsync(int personId, CancellationToken cancellationToken)
        {
            if (personId <= 0)
            {
                return (false, ServiceResult<bool>.ValidationError("InvalidPersonId"));
            }

            if (!_currentUser.TryGetUserId(out int currentUserId))
            {
                return (false, ServiceResult<bool>.Unauthorized("UserNotAuthenticated"));
            }

            // إذا كان المشرف يحمل صلاحية Admin أو Employee فيسمح له مباشرة
            if (_currentUser.HasAdminOrEmployeeRole())
            {
                return (true, null);
            }

            // التحقق من أن الـ UserID الحالي يمتلك هذا الـ PersonID استناداً إلى جدول Users
            bool isOwner = await _unitOfWork.Users.ExistsAsync(u => u.UserId == currentUserId && u.PersonId == personId, cancellationToken);
            if (!isOwner)
            {
                return (false, ServiceResult<bool>.Forbidden("NotAllowed"));
            }

            return (true, null);
        }

        private static readonly Expression<Func<Person, PersonDto>> PersonProjection = p => new PersonDto
        {
            PersonId = p.PersonId,
            FullName = p.FirstName + " " + p.SecondName + " " + (p.ThirdName ?? "") + " " + p.LastName,
            Email = p.Email,
            MobilePhone = p.MobilePhone
        };

        private static readonly Expression<Func<Person, PersonDetailsDto>>
            PersonDetailsProjection = p => new PersonDetailsDto
        {
            PersonId = p.PersonId,
            FullName = p.FirstName + " " + p.SecondName + " " + (p.ThirdName ?? "") + " " + p.LastName,
            Email = p.Email,
            MobilePhone = p.MobilePhone,
            IsDeleted = p.IsDeleted,
            CreatedDate = p.CreatedDate,
            CreatedByUserId = p.CreatedByUserId,
            EditedDate = p.EditedDate,
            EditedByUserId = p.EditedByUserId
        };
    }
}
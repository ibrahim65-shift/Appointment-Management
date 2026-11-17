using AppointmentManagement.Business.Common.Results;
using AppointmentManagement.Business.DTOs.Registration;
using AppointmentManagement.Business.DTOs.Users;
using AppointmentManagement.Business.Interfaces.Auth;
using AppointmentManagement.Business.Interfaces.Services;
using AppointmentManagement.Business.Interfaces.UnitOfWork;
using AppointmentManagement.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AppointmentManagement.Business.Services.Registration
{
    public class UserRegistrationService : IUserRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<UserRegistrationService> _logger;
        private readonly UserRegistrationValidator _validator;

        public UserRegistrationService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ILogger<UserRegistrationService> logger,
            UserRegistrationValidator validator)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _logger = logger;
            _validator = validator;
        }

        public async Task<ServiceResult<UserDto>> RegisterNewUserAsync(RegisterUserDto dto, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var validationResult = _validator.ValidateUserRegistration(dto);
            if (!validationResult.IsValid)
                return ServiceResult<UserDto>.ValidationFail(validationResult);

            if (await _unitOfWork.People.ExistsAsync(p => p.Email == dto.Email, cancellationToken))
                return ServiceResult<UserDto>.BusinessRule("EmailAlreadyExists");

            if (await _unitOfWork.People.ExistsAsync(p => p.MobilePhone == dto.MobilePhone, cancellationToken))
                return ServiceResult<UserDto>.BusinessRule("MobilePhoneAlreadyExists");

            if (await _unitOfWork.Users.ExistsAsync(u => u.UserName == dto.UserName, cancellationToken))
                return ServiceResult<UserDto>.BusinessRule("UserNameAlreadyExists");

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var person = new Person
                {
                    FirstName = dto.FirstName,
                    SecondName = dto.SecondName,
                    ThirdName = dto.ThirdName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    MobilePhone = dto.MobilePhone,
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.People.AddAsync(person, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var user = new User
                {
                    PersonId = person.PersonId,
                    UserName = dto.UserName,
                    PasswordHash = _passwordHasher.HashPassword(dto.Password),
                    RoleId = dto.RoleId,
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.Users.AddAsync(user, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var profile = new UserProfile
                {
                    UserId = user.UserId,
                    PreferredLanguage = dto.PreferredLanguage,
                    TimeZone = dto.TimeZone ?? "UTC",
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.UserProfiles.AddAsync(profile, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation("New user registered successfully. UserId: {UserId}, UserName: {UserName}", user.UserId, user.UserName);

                return ServiceResult<UserDto>.Created(new UserDto
                {
                    UserId = user.UserId,
                    FullName = (person.FirstName ?? "") + " " + (person.SecondName ?? "") + " " + (person.ThirdName != null ? person.ThirdName + " " : "") + (person.LastName ?? ""),
                    UserName = user.UserName
                });
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "An error occurred while registering a new user: {UserName}", dto.UserName);
                return ServiceResult<UserDto>.Failure("RegisterNewUserFailed");
            }
        }
    }
}
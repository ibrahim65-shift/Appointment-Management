
namespace AppointmentManagement.Business.DTOs.Registration
{
    public class RegisterUserDto
    {
        // Person

        public string FirstName { get; init; } = string.Empty;
        public string SecondName { get; init; } = string.Empty;
        public string? ThirdName { get; init; }
        public string LastName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string MobilePhone { get; init; } = string.Empty;

        // User

        public string UserName { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public int RoleId { get; init; }

        // User Profile

        public string? PreferredLanguage { get; init; } 
        public string? TimeZone { get; init; } 

    }
}

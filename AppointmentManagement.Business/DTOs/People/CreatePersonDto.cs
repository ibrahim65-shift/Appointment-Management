
namespace AppointmentManagement.Business.DTOs.People
{
    public class CreatePersonDto
    {
        public string FirstName { get; init; } = string.Empty;
        public string SecondName { get; init; } = string.Empty;
        public string? ThirdName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string MobilePhone { get; init; } = string.Empty;

    }
}

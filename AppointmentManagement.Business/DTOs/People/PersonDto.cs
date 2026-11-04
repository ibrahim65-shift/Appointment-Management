
namespace AppointmentManagement.Business.DTOs.People
{
    public class PersonDto
    {
        public int PersonId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string MobilePhone { get; init; } = string.Empty;
    }
}


using AppointmentManagement.Domain.Common;

namespace AppointmentManagement.Domain.Entities
{

    public class Person
    {
        public int PersonId { get; set; }
        public string FirstName { get; set; } = null!;
        public string SecondName { get; set; } = null!;
        public string? ThirdName { get; set; }
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string MobilePhone { get; set; } = null!;
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? CreatedByUserId { get; set; }

        public DateTime? EditedDate { get; set; }
        public int? EditedByUserId { get; set; }

        // Navigation Properties
        public User CreatedByUser { get; set; } = null!;
        public User? EditedByUser { get; set; }
        public Employee? Employee { get; set; }
        public User? User { get; set; }
    }
}

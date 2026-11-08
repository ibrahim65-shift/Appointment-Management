using AppointmentManagement.Domain.Common;

namespace AppointmentManagement.Domain.Entities
{

    public class User 
    {
        public int UserId { get; set; }
        public int PersonId { get; set; }
        public string UserName { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? CreatedByUserId { get; set; }

        public DateTime? EditedDate { get; set; }
        public int? EditedByUserId { get; set; }


        // Relationships

        public Person Person { get; set; } = null!;
        public Role Role { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public User? EditedByUser { get; set; }
        public ICollection<User> CreatedUsers { get; set; } = new List<User>();
        public ICollection<User> EditedUsers { get; set; } = new List<User>();
        public UserProfile? UserProfile { get; set; }


        // Appointments

        public ICollection<Appointment> CreatedAppointments { get; set; } = new List<Appointment>();
        public ICollection<Appointment> CustomerAppointments { get; set; } = new List<Appointment>();
        public ICollection<Appointment> EditedAppointments { get; set; } = new List<Appointment>();


        // Employees

        public ICollection<Employee> CreatedEmployees { get; set; } = new List<Employee>();
        public ICollection<Employee> EditedEmployees { get; set; } = new List<Employee>();


        // People

        public ICollection<Person> CreatedPeople { get; set; } = new List<Person>();
        public ICollection<Person> EditedPeople { get; set; } = new List<Person>();


        // Services

        public ICollection<Service> CreatedServices { get; set; } = new List<Service>();
        public ICollection<Service> EditedServices { get; set; } = new List<Service>();


        // Payments

        public ICollection<Payment> CreatedPayments { get; set; } = new List<Payment>();

        public ICollection<Payment> EditedPayments { get; set; } = new List<Payment>();


        // Reviews

        public ICollection<Review> CreatedReviews { get; set; } = new List<Review>();
        public ICollection<Review> EditedReviews { get; set; } = new List<Review>();

        // Refresh Tokens

        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
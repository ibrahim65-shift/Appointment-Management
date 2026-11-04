
namespace AppointmentManagement.Domain.Entities
{

    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = null!;


        // Navigation Properties
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}

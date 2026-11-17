
namespace AppointmentManagement.Business.DTOs.Reviews
{
    public class CreateReviewDto
    {
        public int AppointmentID { get; init; }
        public byte Rating { get; init; } // من 1 إلى 5
        public string? Comment { get; init; }
    }
}

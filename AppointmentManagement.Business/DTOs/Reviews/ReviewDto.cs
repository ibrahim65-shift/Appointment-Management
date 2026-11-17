namespace AppointmentManagement.Business.DTOs.Reviews
{
    public class ReviewDto
    {
        public int ReviewID { get; init; }
        public string CustomerName { get; init; } = string.Empty;
        public byte Rating { get; init; }
        public string? Comment { get; init; }
        public DateTime CreatedDate { get; init; }
    }
}
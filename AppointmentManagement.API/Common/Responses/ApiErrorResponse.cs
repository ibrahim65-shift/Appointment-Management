namespace AppointmentManagement.API.Common.Responses
{
    public class ApiErrorResponse
    {
        public bool Success { get; init; }
        public IReadOnlyList<ApiError> Errors { get; init; } = [];
    }
}

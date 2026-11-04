namespace AppointmentManagement.API.Common.Responses
{
    public class ApiValidationErrorResponse
    {
        public IReadOnlyList<ApiValidationError> Errors { get; init; } = [];
    }

}

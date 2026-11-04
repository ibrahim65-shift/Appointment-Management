using System.Text.Json.Serialization;

namespace AppointmentManagement.API.Common.Responses
{
    public class ApiError
    {
        public string Type { get; init; } = string.Empty;
        public string? Message { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ApiValidationErrorResponse? Validation { get; init; }
    }
}

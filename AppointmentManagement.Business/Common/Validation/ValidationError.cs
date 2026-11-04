
namespace AppointmentManagement.Business.Common.Validation
{
    public class ValidationError
    {
        public string FieldName { get; init; } = string.Empty;
        public string MessageKey { get; init; } = string.Empty;
    }
}

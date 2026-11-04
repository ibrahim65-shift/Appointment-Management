using AppointmentManagement.Business.Common.Validation;

namespace AppointmentManagement.Business.Common.Results
{
    public class ServiceError
    {
        public enServiceErrorType Type { get; init; }
        public string Code { get; init; } = string.Empty;
        public ValidationResult? Validation {  get; init; }
    }
}

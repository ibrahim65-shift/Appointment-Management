

namespace AppointmentManagement.Business.Common.Validation
{
    public class ValidationResult
    {
        private readonly List<ValidationError> _errors = [];
        public IReadOnlyList<ValidationError> Errors => _errors;
        public bool IsValid => _errors.Count == 0;
        public void Add(string fieldName , string messageKey)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fieldName);
            ArgumentException.ThrowIfNullOrWhiteSpace(messageKey);

            _errors.Add(new ValidationError
            {
                FieldName = fieldName,
                MessageKey = messageKey
            });
        }
    }
}

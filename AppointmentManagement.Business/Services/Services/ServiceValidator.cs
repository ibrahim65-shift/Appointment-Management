
using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.Services;

namespace AppointmentManagement.Business.Services.Services
{
    public class ServiceValidator
    {
        public ValidationResult ValidateCreate(CreateServiceDto dto)
        {
            return ValidateCommon(dto.ServiceName, dto.EstimatedDurationMinutes, dto.Price, dto.Description);
        }
        public ValidationResult ValidateUpdate(UpdateServiceDto dto)
        {
            return ValidateCommon(dto.ServiceName, dto.EstimatedDurationMinutes, dto.Price, dto.Description);
        }
        private ValidationResult ValidateCommon(string ServiceName, int EstimatedDurationMinutes, decimal Price, string? Description)
        {
            var list = new ValidationResult();

            if (string.IsNullOrWhiteSpace(ServiceName))
                list.Add(nameof(ServiceName), "ServiceNameRequired");
            else if (ServiceName.Length > 200)
                list.Add(nameof(ServiceName), "ServiceNameMaxLength");

            if (EstimatedDurationMinutes < 0)
                list.Add(nameof(EstimatedDurationMinutes), "DurationMinutesInvalid");

            if (Price < 0)
                list.Add(nameof(Price), "PriceInvalid");

            if (!string.IsNullOrWhiteSpace(Description) && Description.Length > 500)
                list.Add(nameof(Description), "DescriptionMaxLength");

            return list;
        }

    }
}

using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.Payments;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Business.Services.Payments
{
    public class PaymentValidator
    {
        public ValidationResult ValidateCreate(CreatePaymentDto dto)
        {
            var result = new ValidationResult();

            if (dto.AppointmentID <= 0)
                result.Add(nameof(dto.AppointmentID), "InvalidAppointmentId");

            if (dto.PaymentMethodID <= 0 || !Enum.IsDefined(typeof(enPaymentMethod), dto.PaymentMethodID))
                result.Add(nameof(dto.PaymentMethodID), "InvalidPaymentMethodId");

            return result;
        }
        public ValidationResult ValidateUpdate(UpdatePaymentDto dto)
        {
            var result = new ValidationResult();

            if (dto.Amount <= 0)
                result.Add(nameof(dto.Amount), "AmountMustBeGreaterThanZero");

            if (dto.PaymentMethodID <= 0 || !Enum.IsDefined(typeof(enPaymentMethod), dto.PaymentMethodID))
                result.Add(nameof(dto.PaymentMethodID), "InvalidPaymentMethodId");

            return result;
        }
        public ValidationResult ValidateUpdateStatus(UpdatePaymentStatusDto dto)
        {
            var result = new ValidationResult();

            if (dto.PaymentStatusID <= 0 || !Enum.IsDefined(typeof(enPaymentStatus), dto.PaymentStatusID))
                result.Add(nameof(dto.PaymentStatusID), "InvalidPaymentStatusId");

            return result;
        }

    }
}

using AppointmentManagement.Business.Common.Helpers;
using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.People;

namespace AppointmentManagement.Business.Services.People
{
    public class PersonValidator
    {
        public ValidationResult ValidateCreatePerson(CreatePersonDto dto)
        {
            var list = new ValidationResult();

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                list.Add(nameof(dto.FirstName), "FirstNameRequired");

            if (string.IsNullOrWhiteSpace(dto.SecondName))
                list.Add(nameof(dto.SecondName), "SecondNameRequired");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                list.Add(nameof(dto.LastName), "LastNameRequired");

            if (string.IsNullOrWhiteSpace(dto.Email))
                list.Add(nameof(dto.Email), "EmailRequired");
            else
            {
                if (!Util.IsValidEmail(dto.Email))
                    list.Add(nameof(dto.Email), "EmailNotValid");
            }

            if (string.IsNullOrWhiteSpace(dto.MobilePhone))
                list.Add(nameof(dto.MobilePhone), "MobilePhoneRequired");
            else
            {
                if (!Util.IsValidMobilePhone(dto.MobilePhone))
                    list.Add(nameof(dto.MobilePhone), "MobilePhoneNotValid");
            }

            return list;
        }
        public ValidationResult ValidateUpdatePerson(UpdatePersonDto dto)
        {
            var list = new ValidationResult();

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                list.Add(nameof(dto.FirstName), "FirstNameRequired");

            if (string.IsNullOrWhiteSpace(dto.SecondName))
                list.Add(nameof(dto.SecondName), "SecondNameRequired");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                list.Add(nameof(dto.LastName), "LastNameRequired");

            return list;
        }
        public ValidationResult ValidateEmail(UpdateEmailDto dto)
        {
            var list = new ValidationResult();

            if (string.IsNullOrWhiteSpace(dto.Email))
                list.Add(nameof(dto.Email), "EmailRequired");
            else
            {
                if (!Util.IsValidEmail(dto.Email))
                    list.Add(nameof(dto.Email), "EmailNotValid");
            }

            return list;
        }
        public ValidationResult ValidateMobilePhone(UpdateMobilePhoneDto dto)
        {
            var list = new ValidationResult();

            if (string.IsNullOrWhiteSpace(dto.MobilePhone))
                list.Add(nameof(dto.MobilePhone), "MobilePhoneRequired");
            else
            {
                if (!Util.IsValidMobilePhone(dto.MobilePhone))
                    list.Add(nameof(dto.MobilePhone), "MobilePhoneNotValid");
            }

            return list;
        }
    }
}

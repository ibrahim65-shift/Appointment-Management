using AppointmentManagement.Business.Common.Validation;
using AppointmentManagement.Business.DTOs.Reviews;

namespace AppointmentManagement.Business.Services.Reviews
{
    public class ReviewValidator
    {
        public ValidationResult ValidateCreate(CreateReviewDto dto)
        {
            var result = new ValidationResult();

            if (dto.AppointmentID <= 0)
                result.Add(nameof(dto.AppointmentID), "InvalidAppointmentId");

            if (dto.Rating < 1 || dto.Rating > 5)
                result.Add(nameof(dto.Rating), "RatingMustBeBetween1And5");

            if (!string.IsNullOrEmpty(dto.Comment) && dto.Comment.Length > 500)
                result.Add(nameof(dto.Comment), "CommentExceedsMaxLength");

            return result;
        }
        public ValidationResult ValidateUpdate(UpdateReviewDto dto)
        {
            var result = new ValidationResult();

            if (dto.Rating < 1 || dto.Rating > 5)
                result.Add(nameof(dto.Rating), "RatingMustBeBetween1And5");

            if (!string.IsNullOrEmpty(dto.Comment) && dto.Comment.Length > 500)
                result.Add(nameof(dto.Comment), "CommentExceedsMaxLength");

            return result;
        }
    }
}
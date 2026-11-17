using AppointmentManagement.API.Common.Localization;
using AppointmentManagement.API.Common.Responses;
using AppointmentManagement.Business.Common.Localization.Shared;
using AppointmentManagement.Business.Common.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AppointmentManagement.API.Extensions
{
    public static class ServiceResultExtensions
    {
        public static IActionResult ToActionResult<T>(this ControllerBase controller,
            ServiceResult<T> result,IStringLocalizer serviceLocalizer) 
        {
            ArgumentNullException.ThrowIfNull(controller);
            ArgumentNullException.ThrowIfNull(result);
            ArgumentNullException.ThrowIfNull(serviceLocalizer);

            if (result.Success)
            {
                if (result.IsCreated)
                {
                    return controller.StatusCode(StatusCodes.Status201Created,result.Data);
                }

                return controller.Ok(result.Data);
            }

            // اللمسة العبقريّة: دمج Localizer الخدمة مع SharedResources داخلياً بوسطة الكلاس الوسيط
            var factory = controller.HttpContext.RequestServices.GetRequiredService<IStringLocalizerFactory>();
            var sharedLocalizer = factory.Create(typeof(SharedResources));

            // الآن أصبح لدينا Localizer موحد ذكي يبحث في الاثنين معاً!
            IStringLocalizer unifiedLocalizer = new FallbackStringLocalizer(serviceLocalizer, sharedLocalizer);

            if (result.Errors is null || result.Errors.Count == 0)
            {
                return controller.StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new ApiErrorResponse
                    {
                        Success = false,
                        Errors = new List<ApiError>
                        {
                            new ApiError
                            {
                                Type = enServiceErrorType.Failure.ToString(),
                                Message = unifiedLocalizer["UnexpectedError"] 
                            }
                        }
                    });
            }

            var errorResponse = new ApiErrorResponse
            {
                Success = false,
                Errors = result.Errors.Select(error => new ApiError
                {
                    Type = error.Type.ToString(),

                    Message = error.Type == enServiceErrorType.ValidationFail
                        ? unifiedLocalizer["ValidationFailed"] 
                        : error.Code is not null ? unifiedLocalizer[error.Code] : null,

                    Validation = error.Validation is null || error.Validation.Errors.Count == 0
                        ? null
                        : new ApiValidationErrorResponse
                        {
                            Errors = error.Validation.Errors.Select(e => new ApiValidationError
                            {
                                Field = e.FieldName,
                                Message = unifiedLocalizer[e.MessageKey] 
                            }).ToList()
                        }
                }).ToList()
            };

            var firstErrorType = result.Errors[0].Type;

            return firstErrorType switch
            {
                enServiceErrorType.ValidationFail => controller.BadRequest(errorResponse),
                enServiceErrorType.ValidationError => controller.BadRequest(errorResponse),
                enServiceErrorType.Unauthorized => controller.Unauthorized(errorResponse),
                enServiceErrorType.Forbidden => controller.StatusCode(StatusCodes.Status403Forbidden, errorResponse),
                enServiceErrorType.NotFound => controller.NotFound(errorResponse),
                enServiceErrorType.Conflict => controller.Conflict(errorResponse),
                enServiceErrorType.BusinessRule => controller.UnprocessableEntity(errorResponse),
                _ => controller.StatusCode(StatusCodes.Status500InternalServerError, errorResponse)
            };
        }
    }
}
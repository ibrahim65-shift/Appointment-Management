using AppointmentManagement.Business.Common.Validation;

namespace AppointmentManagement.Business.Common.Results;

public class ServiceResult<T>
{
    public bool Success { get; private init; }
    public bool IsCreated { get; private init; }
    public T? Data { get; private init; }
    public IReadOnlyList<ServiceError> Errors { get; private init; } = [];

    public static ServiceResult<T> Ok(T data)
    {
        return new ServiceResult<T>
        {
            Success = true,
            IsCreated = false,
            Data = data
        };
    }
    public static ServiceResult<T> Created(T data)
    {
        return new ServiceResult<T>
        {
            Success = true,
            IsCreated = true,
            Data = data
        };
    }
    public static ServiceResult<T> Fail(params ServiceError[] errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        if (errors.Length == 0)
            throw new ArgumentException("At least one service error is required.", nameof(errors));

        return new ServiceResult<T>
        {
            Success = false,
            Errors = errors
        };
    }
    public static ServiceResult<T> ValidationFail(
        ValidationResult validationResult)
    {
        ArgumentNullException.ThrowIfNull(validationResult);

        return Fail(
            new ServiceError
            {
                Type = enServiceErrorType.ValidationFail,
                Validation = validationResult
            });
    }
    public static ServiceResult<T> ValidationError(string code)
    {
        return Fail(
            new ServiceError
            {
                Type = enServiceErrorType.ValidationError,
                Code = code
            });
    }
    public static ServiceResult<T> NotFound(string code)
    {
        return Fail(
            new ServiceError
            {
                Type = enServiceErrorType.NotFound,
                Code = code
            });
    }
    public static ServiceResult<T> Conflict(string code)
    {
        return Fail(
            new ServiceError
            {
                Type = enServiceErrorType.Conflict,
                Code = code
            });
    }
    public static ServiceResult<T> BusinessRule(string code)
    {
        return Fail(
            new ServiceError
            {
                Type = enServiceErrorType.BusinessRule,
                Code = code
            });
    }
    public static ServiceResult<T> Unauthorized(string code)
    {
        return Fail(
            new ServiceError
            {
                Type = enServiceErrorType.Unauthorized,
                Code = code
            });
    }
    public static ServiceResult<T> Forbidden(string code)
    {
        return Fail(
            new ServiceError
            {
                Type = enServiceErrorType.Forbidden,
                Code = code
            });
    }
    public static ServiceResult<T> Failure(string code)
    {
        return Fail(
            new ServiceError
            {
                Type = enServiceErrorType.Failure,
                Code = code
            });
    }
}
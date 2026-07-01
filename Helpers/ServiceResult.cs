namespace GymManagementSystem.Helpers;

public enum ResultStatus
{
    Success,
    NotFound,
    ValidationError,
    Failure
}

public class ServiceResult
{
    public bool IsSuccess => Status == ResultStatus.Success;
    public ResultStatus Status { get; }
    public string? Message { get; }
    public IReadOnlyList<string> Errors { get; }

    protected ServiceResult(
        ResultStatus status,
        string? message = null,
        IEnumerable<string>? errors = null)
    {
        Status = status;
        Message = message;
        Errors = errors?.ToList() ?? new List<string>();
    }

    public static ServiceResult Success(string? message = null)
        => new(ResultStatus.Success, message);

    public static ServiceResult Failure(string error)
        => new(ResultStatus.Failure, null, new[] { error });

    public static ServiceResult Validation(params string[] errors)
        => new(ResultStatus.ValidationError, null, errors);

    public static ServiceResult NotFound(string error)
        => new(ResultStatus.NotFound, null, new[] { error });
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; }

    private ServiceResult(
        ResultStatus status,
        T? data = default,
        string? message = null,
        IEnumerable<string>? errors = null)
        : base(status, message, errors)
    {
        Data = data;
    }

    public static ServiceResult<T> Success(T data, string? message = null)
        => new(ResultStatus.Success, data, message);

    public static new ServiceResult<T> Failure(string error)
        => new(ResultStatus.Failure, default, null, new[] { error });

    public static new ServiceResult<T> Validation(params string[] errors)
        => new(ResultStatus.ValidationError, default, null, errors);

    public static new ServiceResult<T> NotFound(string error)
        => new(ResultStatus.NotFound, default, null, new[] { error });
}
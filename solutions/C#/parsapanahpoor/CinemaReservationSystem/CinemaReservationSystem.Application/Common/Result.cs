namespace CinemaReservationSystem.Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; private set; }
    public string? Error { get; private set; }
    public Dictionary<string, string[]>? Errors { get; private set; }

    private Result(bool isSuccess, T? value, string? error, Dictionary<string, string[]>? errors = null)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        Errors = errors;
    }

    public static Result<T> Success(T value)
    {
        return new Result<T>(true, value, null);
    }

    public static Result<T> Failure(string error)
    {
        return new Result<T>(false, default, error);
    }

    public static Result<T> Failure(Dictionary<string, string[]> errors)
    {
        return new Result<T>(false, default, "Validation failed", errors);
    }

    public static Result<T> Failure(string error, Dictionary<string, string[]> errors)
    {
        return new Result<T>(false, default, error, errors);
    }
}

public class Result
{
    public bool IsSuccess { get; private set; }
    public bool IsFailure => !IsSuccess;
    public string? Error { get; private set; }
    public Dictionary<string, string[]>? Errors { get; private set; }

    private Result(bool isSuccess, string? error, Dictionary<string, string[]>? errors = null)
    {
        IsSuccess = isSuccess;
        Error = error;
        Errors = errors;
    }

    public static Result Success()
    {
        return new Result(true, null);
    }

    public static Result Failure(string error)
    {
        return new Result(false, error);
    }

    public static Result Failure(Dictionary<string, string[]> errors)
    {
        return new Result(false, "Validation failed", errors);
    }

    public static Result Failure(string error, Dictionary<string, string[]> errors)
    {
        return new Result(false, error, errors);
    }
}


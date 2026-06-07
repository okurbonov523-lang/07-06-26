namespace Application.Results;

public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? Error { get; set; }
    public ErrorType? ErrorType { get; set; }

    public static Result<T> Success(T data)
    {
        return new Result<T> { IsSuccess = true, Data = data };
    }

    public static Result<T> Failure(string error, ErrorType errorType = Results.ErrorType.Unknown)
    {
        return new Result<T> { IsSuccess = false, Error = error, ErrorType = errorType };
    }
}
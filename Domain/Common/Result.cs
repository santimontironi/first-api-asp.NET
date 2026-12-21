public sealed class Result
{
    public bool Success { get; private set; }
    public Error? Fail { get; private set; }

    public Result(bool success, Error? fail)
    {
        Success = success;
        Fail = fail;
    }

    public static Result Ok() => new Result(true, null);
    public static Result IsFail(Error error) => new Result(false, error);
}
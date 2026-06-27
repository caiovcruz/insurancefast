using InsuranceFast.Shared.Domain;

namespace InsuranceFast.Shared.Wrapper
{
    public class Result
    {
        public bool IsSuccess { get; }
        public ResultStatus Status { get; }
        public List<Error> Errors { get; }

        public Result(bool success, ResultStatus status, List<Error> errors = null)
        {
            IsSuccess = success;
            Status = status;
            Errors = errors ?? new List<Error>();
        }

        public static Result Success(ResultStatus status = ResultStatus.Ok) =>
            new Result(true, status);

        public static Result Failure(ResultStatus status, Error error) =>
            new Result(false, status, new List<Error> { error });

        public static Result Failure(ResultStatus status, List<Error> errors) =>
            new Result(false, status, errors);
    }

    public class Result<T> : Result
    {
        public T Data { get; }

        public Result(bool success, T data, ResultStatus status, List<Error> errors = null)
            : base(success, status, errors)
        {
            Data = data;
        }

        public static Result<T> Success(T data, ResultStatus status = ResultStatus.Ok) =>
            new Result<T>(true, data, status);

        public static Result<T> Failure(ResultStatus status, Error error) =>
            new Result<T>(false, default, status, new List<Error> { error });

        public static Result<T> Failure(ResultStatus status, List<Error> errors) =>
            new Result<T>(false, default, status, errors);
    }
}

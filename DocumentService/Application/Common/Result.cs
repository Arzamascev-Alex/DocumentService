namespace DocumentService.Application.Common
{
    public class Result
    {
        public bool IsSucces {  get; }
        public bool IsFailure => !IsSucces;
        public string? Error { get; }
        public ErrorType? ErrorType { get; }
        
        protected Result(bool isSucces, string? error, ErrorType? errorType)
        {
            IsSucces = isSucces;
            Error = error;
            ErrorType = errorType;
        }

        public static Result Succes()
        {
            return new Result(true, null, null);
        }

        public static Result Failure(string error, ErrorType errorType)
        {
            return new Result(false, error, errorType);
        }


    }

    public class Result<T> : Result
    {
        public T? Value { get; }

        private Result(bool isSucces, T? value, string? error, ErrorType? errorType) : base(isSucces, error, errorType)
        {
            Value = value;
        }

        public static Result<T> Succes(T value)
        {
            return new Result<T>(true, value, null, null);
        }

        public static new Result<T> Failure(string error, ErrorType errorType)
        {
            return new Result<T>(false, default, error, errorType);
        }
    }


    public enum ErrorType
    {
        Validation = 1,
        NotFound = 2,
        Conflict = 3,
        InvalidOperation = 4
    }
}

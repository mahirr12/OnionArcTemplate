

namespace MHS.OnionArcTemplate.Contracts.Utils
{
    public class ServisResult
    {
        private ServisResult(bool isSuccess, Error error)
        {
            if (isSuccess && error != Error.None ||
                !isSuccess && error == Error.None)
            {
                throw new ArgumentException("Invalid error", nameof(error));
            }

            IsSuccess = isSuccess;
            Error = error;
        }

        public bool IsSuccess { get; }

        public bool IsFailure => !IsSuccess;

        public Error Error { get; }

        public static ServisResult Success() => new(true, Error.None);

        public static ServisResult Failure(Error error) => new(false, error);
    }
}

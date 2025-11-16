using System.Net;

namespace pediatrics_clinic_contracts.Models
{
    public class Result<T>
    {
        public T Data { get; set; } = default!;
        public string ErrorMessage { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
        public virtual bool IsFailure { get { return !IsSuccess; } }

        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
    }

    public static class Result
    {
        public static Result<TResult> Success<TResult>(TResult data)
        {
            return new Result<TResult>
            {
                Data = data,
                IsSuccess = true
            };
        }

        public static Result<TResult> Failed<TResult>(string errorMessage)
        {
            return new Result<TResult>
            {
                ErrorMessage = errorMessage,
                IsSuccess = false,
                StatusCode = HttpStatusCode.InternalServerError
            };
        }
        public static Result<TResult> BadRequest<TResult>(string errorMessage)
        {
            return new Result<TResult>
            {
                ErrorMessage = errorMessage,
                IsSuccess = false,
                StatusCode = HttpStatusCode.BadRequest
            };
        }
        
        public static Result<TResult> NotFound<TResult>(string errorMessage)
        {
            return new Result<TResult>
            {
                ErrorMessage = errorMessage,
                IsSuccess = false,
                StatusCode = HttpStatusCode.NotFound
            };
        }
    }
}
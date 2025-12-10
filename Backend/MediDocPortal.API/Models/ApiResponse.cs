namespace MediDocPortal.API.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; init; }
        public T? Data { get; init; }
        public string? Message { get; init; }
        public ApiError? Error { get; init; }

        public static ApiResponse<T> Ok(T data, string? message = null)
            => new ApiResponse<T> { Success = true, Data = data, Message = message };

        public static ApiResponse<T> Fail(string message, ApiError error)
            => new ApiResponse<T> { Success = false, Message = message, Error = error };
    }

    public class ApiError
    {
        public string Code { get; init; } = string.Empty;
        public string? Detail { get; init; }
        public string? TraceId { get; init; }
    }
}

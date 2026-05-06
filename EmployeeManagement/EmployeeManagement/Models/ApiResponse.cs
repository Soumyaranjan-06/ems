namespace EmployeeManagement.Models
{
    /// <summary>
    /// Standard API response wrapper for all endpoints
    /// Ensures consistent response format across the application
    /// </summary>
    public class ApiResponse<T>
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }

        public static ApiResponse<T> Success(T data, string message = "Operation successful")
        {
            return new ApiResponse<T>
            {
                Status = "success",
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> Error(string message, T? data = default)
        {
            return new ApiResponse<T>
            {
                Status = "error",
                Message = message,
                Data = data
            };
        }
    }

    /// <summary>
    /// Response wrapper without data payload (for operations like delete)
    /// </summary>
    public class ApiResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }

        public static ApiResponse Success(string message = "Operation successful")
        {
            return new ApiResponse
            {
                Status = "success",
                Message = message
            };
        }

        public static ApiResponse Error(string message)
        {
            return new ApiResponse
            {
                Status = "error",
                Message = message
            };
        }
    }
}

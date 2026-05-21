namespace ComputerStoreApiEF.BLL.Common
{
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string? ErrorMessage { get; set; }
        public T? Data { get; set; }

        public static ServiceResult<T> Ok(T data) =>
            new ServiceResult<T>
            {
                Success = true,
                StatusCode = 200,
                Data = data
            };

        public static ServiceResult<T> Created(T data) =>
            new ServiceResult<T>
            {
                Success = true,
                StatusCode = 201,
                Data = data
            };

        public static ServiceResult<T> Fail(string errorMessage, int statusCode = 400) =>
            new ServiceResult<T>
            {
                Success = false,
                StatusCode = statusCode,
                ErrorMessage = errorMessage
            };
    }
}

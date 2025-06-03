namespace WB3C.Common.ApiCalls
{
    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public string? ErrorMessage { get; set; }
        public T? Data { get; set; }

        public ApiResponse()
        {
        }

        public ApiResponse(int statusCode, T? data , string? errorMessage = null)
        {
            StatusCode = statusCode;
            Data = data;
            ErrorMessage = errorMessage;
        }

        public bool IsSuccess => StatusCode >= 200 && StatusCode < 300;
    }
}

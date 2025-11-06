namespace Middleware.Models
{
    public class ApiResponseModel<T>
    {
        public HeaderModel Header { get; set; } = default!;
        public T? Data { get; set; }
    }


    public class HeaderModel
    {
        public int ReponseCode { get; set; }
        public string Message { get; set; } = default!;
        public bool Success { get; set; }
        public List<string>? ErrorList { get; set; }
    }
}

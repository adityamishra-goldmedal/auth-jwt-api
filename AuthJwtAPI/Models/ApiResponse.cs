namespace AuthJwtAPI.Models
{
    public class ApiResponse<T>
    {
        public bool Result { get; set; }
        public string Message { get; set; }
        public DateTime Servertime { get; set; } = DateTime.UtcNow;
        public T Data { get; set; }
    }
}

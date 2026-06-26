namespace Assignment.Server.DTOs.Customer
{
    public class CustomerLogDto
    {
        public Guid LogId { get; set; }

        public DateTime RequestTime { get; set; }

        public int HttpStatus { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? ValidationDetails { get; set; }

        public string ProcessStatus { get; set; } = string.Empty;
    }
}

namespace Assignment.Server.Entities
{
    public class CustomerLogEntity
    {
        public Guid LogId { get; set; }

        public DateTime RequestTime { get; set; }

        public string RawPayload { get; set; } = string.Empty;

        public int HttpStatus { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? ValidationDetails { get; set; }

        public string ProcessStatus { get; set; } = string.Empty;

        public string? ProcessError { get; set; }
    }
}

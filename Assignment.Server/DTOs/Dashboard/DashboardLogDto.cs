namespace Assignment.Server.DTOs.Dashboard
{
    public class DashboardLogDto
    {
        public Guid ReferenceId { get; set; }

        public string Domain { get; set; } = string.Empty;

        public DateTime RequestTime { get; set; }

        public int HttpStatus { get; set; }

        public string? ValidationDetails { get; set; }

        public string ProcessStatus { get; set; } = string.Empty;
    }
}
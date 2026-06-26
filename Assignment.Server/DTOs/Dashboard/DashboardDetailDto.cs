namespace Assignment.Server.DTOs.Dashboard
{
    public class DashboardDetailDto
    {
        public Guid ReferenceId { get; set; }

        public string Domain { get; set; } = string.Empty;

        public string RawPayload { get; set; } = string.Empty;

        public string? ValidationDetails { get; set; }

        public string? ProcessError { get; set; }

        public string ProcessStatus { get; set; } = string.Empty;
    }
}
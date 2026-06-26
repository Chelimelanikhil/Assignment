namespace Assignment.Server.DTOs.Common
{
    public class ApiSuccessResponseDto
    {
        public string Status { get; set; } = "Success";

        public string Message { get; set; } = string.Empty;

        public Guid ReferenceId { get; set; }
    }
}

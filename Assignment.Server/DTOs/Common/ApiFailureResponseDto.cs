namespace Assignment.Server.DTOs.Common
{
    public class ApiFailureResponseDto
    {
        public string Status { get; set; } = "Failure";

        public string Message { get; set; } = string.Empty;

        public List<ValidationErrorDto> ValidationErrors { get; set; } = new();
    }
}

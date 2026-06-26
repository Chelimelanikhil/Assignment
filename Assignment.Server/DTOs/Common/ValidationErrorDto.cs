namespace Assignment.Server.DTOs.Common
{
    public class ValidationErrorDto
    {
        public string Field { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;
    }
}

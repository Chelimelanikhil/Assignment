namespace Assignment.Server.DTOs.Common
{
    public class ValidationResult
    {
        public bool IsValid => !Errors.Any();

        public List<ValidationErrorDto> Errors { get; set; } = new();
    }
}

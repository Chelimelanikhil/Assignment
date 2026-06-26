using Assignment.Server.DTOs.Common;
using Assignment.Server.DTOs.Customer;
using System.Text.RegularExpressions;

namespace Assignment.Server.Validators
{

    public class CustomerValidator : ICustomerValidator
    {
        public ValidationResult Validate(CustomerRequestDto request)
        {
            var result = new ValidationResult();

            // Required fields
            ValidateRequired(request.CustomerCode, nameof(request.CustomerCode), result);
            ValidateRequired(request.CustomerName, nameof(request.CustomerName), result);
            ValidateRequired(request.ContactNo, nameof(request.ContactNo), result);
            ValidateRequired(request.Email, nameof(request.Email), result);

            ValidateRequired(request.CityCode, nameof(request.CityCode), result);
            ValidateRequired(request.CityName, nameof(request.CityName), result);

            ValidateRequired(request.RegionCode, nameof(request.RegionCode), result);
            ValidateRequired(request.RegionName, nameof(request.RegionName), result);

            ValidateRequired(request.CustomerType, nameof(request.CustomerType), result);

            // Email
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var regex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                if (!Regex.IsMatch(request.Email, regex))
                {
                    result.Errors.Add(new ValidationErrorDto
                    {
                        Field = nameof(request.Email),
                        Reason = "Invalid email format."
                    });
                }
            }

            // Business Rule
            if (!request.CustomerType.Equals("CASH", StringComparison.OrdinalIgnoreCase))
            {
                if (request.CreditLimit <= 0)
                {
                    result.Errors.Add(new ValidationErrorDto
                    {
                        Field = nameof(request.CreditLimit),
                        Reason = "CreditLimit must be greater than zero."
                    });
                }

                if (request.CreditDays <= 0)
                {
                    result.Errors.Add(new ValidationErrorDto
                    {
                        Field = nameof(request.CreditDays),
                        Reason = "CreditDays must be greater than zero."
                    });
                }
            }

            return result;
        }

        private static void ValidateRequired(
            string? value,
            string field,
            ValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                result.Errors.Add(new ValidationErrorDto
                {
                    Field = field,
                    Reason = "Field is required."
                });
            }
        }
    }
}

using Assignment.Server.DTOs.Common;
using Assignment.Server.DTOs.Customer;

namespace Assignment.Server.Validators
{
    public interface ICustomerValidator
    {
        ValidationResult Validate(CustomerRequestDto request);
    }
}

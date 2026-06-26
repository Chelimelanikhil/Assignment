using Assignment.Server.DTOs.Common;
using Assignment.Server.DTOs.Item;

namespace Assignment.Server.Validators
{
    public interface IItemValidator
    {
        ValidationResult Validate(ItemRequestDto request);
    }
}

using Assignment.Server.DTOs.Common;
using Assignment.Server.DTOs.Item;

namespace Assignment.Server.Validators
{
    public class ItemValidator : IItemValidator
    {
        public ValidationResult Validate(ItemRequestDto request)
        {
            var result = new ValidationResult();

            if (request == null)
            {
                result.Errors.Add(new ValidationErrorDto
                {
                    Field = "Request",
                    Reason = "Request body is required."
                });

                return result;
            }

            if (request.Material == null)
            {
                result.Errors.Add(new ValidationErrorDto
                {
                    Field = "Material",
                    Reason = "Material object is required."
                });

                return result;
            }

            var material = request.Material;

            ValidateRequired(material.ItemCode, "ItemCode", result);
            ValidateRequired(material.ItemName, "ItemName", result);
            ValidateRequired(material.SalesOrgCode, "SalesOrgCode", result);
            ValidateRequired(material.BaseUOM, "BaseUOM", result);
            ValidateRequired(material.BrandCode, "BrandCode", result);
            ValidateRequired(material.BrandName, "BrandName", result);
            ValidateRequired(material.CategoryCode, "CategoryCode", result);
            ValidateRequired(material.CategoryName, "CategoryName", result);

            // IsActive should be 0 or 1
            if (material.IsActive != "0" &&
                material.IsActive != "1")
            {
                result.Errors.Add(new ValidationErrorDto
                {
                    Field = "IsActive",
                    Reason = "IsActive must be either '0' or '1'."
                });
            }

            // UOM List
            if (material.UomList == null ||
                !material.UomList.Any())
            {
                result.Errors.Add(new ValidationErrorDto
                {
                    Field = "UomList",
                    Reason = "At least one UOM is required."
                });
            }
            else
            {
                foreach (var uom in material.UomList)
                {
                    ValidateRequired(uom.Uom, "Uom", result);

                    if (uom.ConversionFactor <= 0)
                    {
                        result.Errors.Add(new ValidationErrorDto
                        {
                            Field = "ConversionFactor",
                            Reason = "Conversion Factor must be greater than zero."
                        });
                    }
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
                    Reason = $"{field} is required."
                });
            }
        }
    }
}
namespace Assignment.Server.DTOs.Item
{
    public class ItemUomDto
    {
        public string Uom { get; set; } = string.Empty;

        public decimal ConversionFactor { get; set; }
    }
}

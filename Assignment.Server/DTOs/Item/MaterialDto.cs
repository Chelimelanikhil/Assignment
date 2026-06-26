namespace Assignment.Server.DTOs.Item
{
    public class MaterialDto
    {
        public string ItemCode { get; set; } = string.Empty;

        public string ItemName { get; set; } = string.Empty;

        public string SalesOrgCode { get; set; } = string.Empty;

        public string BaseUOM { get; set; } = string.Empty;

        public string BrandCode { get; set; } = string.Empty;

        public string BrandName { get; set; } = string.Empty;

        public string CategoryCode { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public bool IsBatchEnabled { get; set; }

        public string IsActive { get; set; } = string.Empty;

        public List<ItemUomDto> UomList { get; set; } = new();
    }
}

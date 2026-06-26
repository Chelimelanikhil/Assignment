namespace Assignment.Server.Entities
{
    public class ItemEntity
    {
        public int ItemId { get; set; }

        public string ItemCode { get; set; } = string.Empty;

        public string ItemName { get; set; } = string.Empty;

        public string? ArabicDescription { get; set; }

        public string SalesOrgCode { get; set; } = string.Empty;

        public int BaseUomId { get; set; }

        public int BrandId { get; set; }

        public int CategoryId { get; set; }

        public bool IsBatchEnabled { get; set; }

        public bool IsActive { get; set; }

        public string? BusinessType { get; set; }

        public string? BusinessTypeDescription { get; set; }
    }
}

namespace Assignment.Server.Entities
{
    public class ItemUomConversionEntity
    {
        public int ConversionId { get; set; }

        public int ItemId { get; set; }

        public int UomId { get; set; }

        public decimal ConversionFactor { get; set; }
    }
}

namespace Assignment.Server.Entities
{
    public class CustomerEntity
    {
        public int CustomerId { get; set; }

        public string CustomerCode { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string? ArabicDescription { get; set; }

        public string? ParentCustomerCode { get; set; }

        public string? ParentCustomerName { get; set; }

        public string ContactNo { get; set; } = string.Empty;

        public string? Fax { get; set; }

        public string Email { get; set; } = string.Empty;

        public string? Address1 { get; set; }

        public string? Address2 { get; set; }

        public string? Address3 { get; set; }

        public string? Address4 { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string? ContactPersonName { get; set; }

        public int CityId { get; set; }

        public int PaymentTermId { get; set; }

        public int ChannelId { get; set; }

        public string CustomerType { get; set; } = string.Empty;

        public decimal CreditLimit { get; set; }

        public bool IsActive { get; set; }

        public bool IsBlocked { get; set; }

        public string? PriceListCode { get; set; }

        public string? CustomerGroupCode { get; set; }

        public string? CustomerGroupName { get; set; }

        public string? SubChannelCode { get; set; }

        public string? SubChannelName { get; set; }
    }
}

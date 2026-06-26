namespace Assignment.Server.DTOs.Customer
{
    public class CustomerRequestDto
    {
        // Customer Details
        public string CustomerCode { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string? ArabicDescription { get; set; }

        public string? ParentCustomerCode { get; set; }

        public string? ParentCustomerName { get; set; }

        // Contact Details
        public string ContactNo { get; set; } = string.Empty;

        public string? Fax { get; set; }

        public string Email { get; set; } = string.Empty;

        public string? ContactPersonName { get; set; }

        // Address
        public string? Address1 { get; set; }

        public string? Address2 { get; set; }

        public string? Address3 { get; set; }

        public string? Address4 { get; set; }

        // Location
        public decimal? Longitude { get; set; }

        public decimal? Latitude { get; set; }

        // City
        public string CityCode { get; set; } = string.Empty;

        public string CityName { get; set; } = string.Empty;

        public string? CityNameArabic { get; set; }

        // Region
        public string RegionCode { get; set; } = string.Empty;

        public string RegionName { get; set; } = string.Empty;

        // Price List
        public string? PriceListCode { get; set; }

        // Customer Group
        public string? CustomerGroupCode { get; set; }

        public string? CustomerGroupName { get; set; }

        // Credit
        public decimal CreditLimit { get; set; }

        public int CreditDays { get; set; }

        // Payment Term
        public string? PaymentTermCode { get; set; }

        public string? PaymentTermName { get; set; }

        // Customer Type
        public string CustomerType { get; set; } = string.Empty;

        // Channel
        public string? ChannelCode { get; set; }

        public string? ChannelName { get; set; }

        // Sub Channel
        public string? SubChannelCode { get; set; }

        public string? SubChannelName { get; set; }

        // Status
        public bool IsActive { get; set; }

        public bool IsBlocked { get; set; }
    }
}
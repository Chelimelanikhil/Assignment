namespace Assignment.Server.DTOs.Customer
{
    public class CustomerRequestDto
    {
        public string CustomerCode { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string ContactNo { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string CityCode { get; set; } = string.Empty;

        public string CityName { get; set; } = string.Empty;

        public string RegionCode { get; set; } = string.Empty;

        public string RegionName { get; set; } = string.Empty;

        public string CustomerType { get; set; } = string.Empty;

        public decimal CreditLimit { get; set; }

        public int CreditDays { get; set; }

        public bool IsActive { get; set; }

        public bool IsBlocked { get; set; }

        // Optional based on your master data requirements
        public string? ChannelCode { get; set; }

        public string? ChannelName { get; set; }
    }
}

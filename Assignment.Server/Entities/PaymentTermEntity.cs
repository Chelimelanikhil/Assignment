namespace Assignment.Server.Entities
{
    public class PaymentTermEntity
    {
        public int PaymentTermId { get; set; }

        public string PaymentTermCode { get; set; } = string.Empty;

        public string PaymentTermName { get; set; } = string.Empty;

        public int CreditDays { get; set; }
    }
}

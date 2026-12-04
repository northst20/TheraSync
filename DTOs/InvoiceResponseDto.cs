namespace TheraSync.DTOs
{
    public class InvoiceResponseDto
    {
        public Guid Id { get; set; }
        public Guid AppointmentId { get; set; }
        public decimal Amount { get; set; }
        public string BillingCode { get; set; } = default!;
        public string PaymentStatus { get; set; } = default!;
        public DateTime IssuedAtUtc { get; set; }
        public DateTime? PaidAtUtc { get; set; }
    }
}

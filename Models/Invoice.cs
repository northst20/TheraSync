namespace TheraSync.Models
{
    public enum PaymentStatus
    {
        Pending,
        Paid,
        Denied,
        Overdue
    }
    public class Invoice
    {
        public Guid Id { get; set; }
        public Guid AppointmentId { get; set; }
        public decimal Amount { get; set; }
        public string BillingCode { get; set; } = default!;
        public PaymentStatus PaymentStatus { get; set; }
        public DateTime IssuedAtUtc { get; set; }
        public DateTime? PaidAtUtc { get; set; }
        public Appointment Appointment { get; set; } = default!;
    }
}

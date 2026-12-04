namespace TheraSync.Models
{
    public class AuditLog
    {
        public Guid Id { get; set; }
        public string EntityName { get; set; } = default!;
        public string Action { get; set; } = default!;
        public DateTime TimestampUtc { get; set; }
        public string Details { get; set; } = default!;
    }
}

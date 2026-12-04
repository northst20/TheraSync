namespace TheraSync.DTOs
{
    public class AppointmentResponseDto
    {
        public Guid Id { get; set; }
        public DateTime StartTimeUtc { get; set; }
        public DateTime EndTimeUtc { get; set; }
        public string Status { get; set; } = default!;
        public string Reason { get; set; } = default!;

        public Guid PatientId { get; set; }
        public string PatientName { get; set; } = default!;

        public Guid ProviderId { get; set; }
        public string ProviderName { get; set; } = default!;
        public string ProviderSpecialty { get; set; } = default!;
    }
}

namespace TheraSync.Models
{
    public enum AppointmentStatus
    {
        Scheduled,
        Completed,
        Cancelled,
        NoShow
    }
    public class Appointment
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Guid ProviderId { get; set; }
        public DateTime StartTimeUtc { get; set; }
        public DateTime EndTimeUtc { get; set; }
        public AppointmentStatus Status { get; set; }
        public string Reason { get; set; } = default!;
        public Patient Patient { get; set; } = default!;
        public Provider Provider { get; set; } = default!;
        public ClinicalNote? ClinicalNote { get; set; }
        public Invoice? Invoice { get; set; }
    }
}

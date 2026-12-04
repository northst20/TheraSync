namespace TheraSync.Models
{
    public class ClinicalNote
    {
        public Guid Id { get; set; }
        public Guid AppointmentId { get; set; }
        public string Subjective { get; set; } = default!;
        public string Objective { get; set; } = default!;
        public string Assessment { get; set; } = default!;
        public string Plan { get; set; } = default!;
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }

        public Appointment Appointment { get; set; } = default!;
    }
}

namespace TheraSync.DTOs
{
    public class ClinicalNoteResponseDto
    {
        public Guid Id { get; set; }
        public Guid AppointmentId { get; set; }
        public string Subjective { get; set; } = default!;
        public string Objective { get; set; } = default!;
        public string Assessment { get; set; } = default!;
        public string Plan { get; set; } = default!;
        public DateTime CreatedAtUtc { get; set; }
    }
}

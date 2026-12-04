using System.ComponentModel.DataAnnotations;

namespace TheraSync.DTOs
{
    public class CreateAppointmentRequest
    {
        [Required]
        public Guid PatientId { get; set; }

        [Required]
        public Guid ProviderId { get; set; }

        [Required]
        public DateTime StartTimeUtc { get; set; }

        [Required]
        public DateTime EndTimeUtc { get; set; }

        [Required]
        [MaxLength(200)]
        public string Reason { get; set; } = default!;

    }
}

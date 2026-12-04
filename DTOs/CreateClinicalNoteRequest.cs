using System.ComponentModel.DataAnnotations;

namespace TheraSync.DTOs
{
    public class CreateClinicalNoteRequest
    {
        [Required]
        public string Subjective { get; set; } = default!;

        [Required]
        public string Objective { get; set; } = default!;

        [Required]
        public string Assessment { get; set; } = default!;

        [Required]
        public string Plan { get; set; } = default!;
    }
}

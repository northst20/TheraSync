using System.ComponentModel.DataAnnotations;

namespace TheraSync.DTOs
{
    public class CreatePatientRequest
    {
        [Required]
        [MaxLength]
        public string FirstName { get; set; } = default!;

        [Required]
        [MaxLength]
        public string LastName { get; set; } = default!;

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string PhoneNumber { get; set; } = default!;

        public string InsuranceProvider { get; set; } = default!;
        public string InsurancePolicyNumber { get; set; } = default!;
    }
}

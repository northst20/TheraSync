using System.ComponentModel.DataAnnotations;

namespace TheraSync.DTOs
{
    public class CreateProviderRequest
    {
        [Required]
        public string FullName { get; set; } = default!;

        [Required]
        public string Specialty { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string LicenseNumber { get; set; } = default!;
    }
}

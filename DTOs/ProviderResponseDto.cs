namespace TheraSync.DTOs
{
    public class ProviderResponseDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Specialty { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string LicenseNumber { get; set; } = default!;
    }
}

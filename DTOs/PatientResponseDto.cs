namespace TheraSync.DTOs
{
    public class PatientResponseDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string InsuranceProvider { get; set; } = default!;
        public string InsurancePolicyNumber { get; set; } = default!;
    }
}

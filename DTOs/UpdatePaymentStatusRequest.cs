using System.ComponentModel.DataAnnotations;

namespace TheraSync.DTOs
{
    public class UpdatePaymentStatusRequest
    {
        [Required]
        public string Status { get; set; } = default!;
    }
}

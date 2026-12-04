using TheraSync.DTOs;

namespace TheraSync.Services.Interfaces
{
    public interface IBillingService
    {
        Task<InvoiceResponseDto> GenerateInvoiceAsync(Guid appointmentId);
        Task<InvoiceResponseDto> UpdatePaymentStatusAsync(Guid invoiceId, string status);
        Task<List<InvoiceResponseDto>> GetInvoicesAsync();
        Task<InvoiceResponseDto?> GetInvoiceByIdAsync(Guid invoiceId);
        Task<InvoiceResponseDto?> GetInvoiceByAppointmentIdAsync(Guid appointmentId);
    }
}

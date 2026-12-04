using TheraSync.DTOs;
using TheraSync.Models;

namespace TheraSync.Repositories.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<Invoice?> GetByIdAsync(Guid invoiceId);
        Task<List<Invoice>> GetAllAsync();
        Task AddAsync(Invoice invoice);
        Task SaveChangesAsync();
        Task<bool> ExistsForAppointmentAsync(Guid appointmentId);
        Task<Invoice?> GetByAppointmentIdAsync(Guid appointmentId);
    }
}

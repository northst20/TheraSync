using TheraSync.Models;

namespace TheraSync.Repositories.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<Appointment?> GetByIdWithInvoiceAsync(Guid appointmentId);
        Task SaveChangesAsync();
    }
}

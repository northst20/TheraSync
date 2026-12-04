using Microsoft.EntityFrameworkCore;
using TheraSync.Data;
using TheraSync.Models;
using TheraSync.Repositories.Interfaces;

namespace TheraSync.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly ApplicationDbContext _context;

        public AppointmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Appointment?> GetByIdWithInvoiceAsync(Guid appointmentId)
        {
            return await _context.Appointments
                .Include(a => a.Invoice)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

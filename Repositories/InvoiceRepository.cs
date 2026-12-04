using Microsoft.EntityFrameworkCore;
using TheraSync.Data;
using TheraSync.Models;
using TheraSync.Repositories.Interfaces;

namespace TheraSync.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Invoice?> GetByIdAsync(Guid invoiceId)
        {
            return await _context.Invoices
                .FirstOrDefaultAsync(i => i.Id == invoiceId);
        }

        public async Task<Invoice?> GetByAppointmentIdAsync(Guid appointmentId)
        {
            return await _context.Invoices
                .FirstOrDefaultAsync(i => i.AppointmentId == appointmentId);
        }

        public async Task<List<Invoice>> GetAllAsync()
        {
            return await _context.Invoices.ToListAsync();
        }

        public async Task<bool> ExistsForAppointmentAsync(Guid appointmentId)
        {
            return await _context.Invoices.AnyAsync(i => i.AppointmentId == appointmentId);
        }

        public async Task AddAsync(Invoice invoice)
        {
            await _context.Invoices.AddAsync(invoice);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

using TheraSync.DTOs;
using TheraSync.Models;
using TheraSync.Repositories.Interfaces;
using TheraSync.Services.Interfaces;

namespace TheraSync.Services
{
    public class BillingService : IBillingService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly ILogger<BillingService> _logger;

        public BillingService(IInvoiceRepository invoiceRepository, IAppointmentRepository appointmentRepository, ILogger<BillingService> logger)
        {
            _invoiceRepository = invoiceRepository;
            _appointmentRepository = appointmentRepository;
            _logger = logger;
        }

        public async Task<InvoiceResponseDto> GenerateInvoiceAsync(Guid appointmentId)
        {
            _logger.LogInformation("GenerateInvoiceAsync called for appointment {AppointmentId}", appointmentId);

            var appointment = await _appointmentRepository.GetByIdWithInvoiceAsync(appointmentId);

            if (appointment == null)
                throw new KeyNotFoundException("Appointment not found.");

            _logger.LogInformation(
                "Appointment {AppointmentId} loaded. Status: {Status}. Existing navigation invoice null? {InvoiceIsNull}",
                appointmentId,
                appointment.Status,
                appointment.Invoice == null);

            if (appointment.Status != AppointmentStatus.Completed)
                throw new InvalidOperationException("Cannot generate invoice for an appointment that is not completed.");

            var invoiceExists = await _invoiceRepository.ExistsForAppointmentAsync(appointmentId);

            _logger.LogInformation(
                "Direct invoice existence check for appointment {AppointmentId}: {InvoiceExists}",
                appointmentId,
                invoiceExists);

            if (invoiceExists)
                throw new InvalidOperationException("Invoice already exists for this appointment.");

            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                AppointmentId = appointment.Id,
                BillingCode = "CONSULT-001",
                Amount = 150.00m,
                PaymentStatus = PaymentStatus.Pending,
                IssuedAtUtc = DateTime.UtcNow
            };

            await _invoiceRepository.AddAsync(invoice);
            await _invoiceRepository.SaveChangesAsync();

            var invoiceExistsAfterSave = await _invoiceRepository.ExistsForAppointmentAsync(appointmentId);

            _logger.LogInformation(
                "Generated invoice {InvoiceId} for appointment {AppointmentId}. Exists after save: {ExistsAfterSave}",
                invoice.Id,
                appointment.Id,
                invoiceExistsAfterSave);

            return MapToDto(invoice);
        }

        public async Task<InvoiceResponseDto> UpdatePaymentStatusAsync(Guid invoiceId, string status)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);

            if (invoice == null)
                throw new KeyNotFoundException("Invoice not found.");

            if (!Enum.TryParse<PaymentStatus>(status, true, out var parsedStatus))
                throw new InvalidOperationException("Invalid payment status.");

            if (invoice.PaymentStatus == PaymentStatus.Paid && parsedStatus == PaymentStatus.Paid)
                throw new InvalidOperationException("Invoice is already marked as paid.");

            invoice.PaymentStatus = parsedStatus;

            if (parsedStatus == PaymentStatus.Paid)
                invoice.PaidAtUtc = DateTime.UtcNow;

            await _invoiceRepository.SaveChangesAsync();

            _logger.LogInformation("Updated payment status for invoice {invoiceId} to {PaymentStatus}", invoice.Id, invoice.PaymentStatus);

            return MapToDto(invoice);
        }

        public async Task<List<InvoiceResponseDto>> GetInvoicesAsync()
        {
            var invoices = await _invoiceRepository.GetAllAsync();
            return invoices.Select(MapToDto).ToList();
        }

        public async Task<InvoiceResponseDto?> GetInvoiceByIdAsync(Guid invoiceId)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);
            return invoice == null ? null : MapToDto(invoice);
        }

        public async Task<InvoiceResponseDto?> GetInvoiceByAppointmentIdAsync(Guid appointmentId)
        {
            var invoice = await _invoiceRepository.GetByAppointmentIdAsync(appointmentId);
            return invoice == null ? null : MapToDto(invoice);
        }

        private static InvoiceResponseDto MapToDto(Invoice invoice)
        {
            return new InvoiceResponseDto
            {
                Id = invoice.Id,
                AppointmentId = invoice.AppointmentId,
                Amount = invoice.Amount,
                BillingCode = invoice.BillingCode,
                PaymentStatus = invoice.PaymentStatus.ToString(),
                IssuedAtUtc = invoice.IssuedAtUtc,
                PaidAtUtc = invoice.PaidAtUtc
            };
        }
    }
}

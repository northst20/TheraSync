using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheraSync.Data;
using TheraSync.DTOs;
using TheraSync.Models;
using TheraSync.Services.Interfaces;
using Npgsql;

namespace TheraSync.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillingController : ControllerBase
    {
        private readonly IBillingService _billingService;

        public BillingController(IBillingService billingService)
        {
            _billingService = billingService;
        }

        [HttpPost("generate/{appointmentId:guid}")]
        public async Task<IActionResult> GenerateInvoice(Guid appointmentId)
        {
            try
            {
                var result = await _billingService.GenerateInvoiceAsync(appointmentId);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
            {
                return Conflict("An invoice already exists for this appointment.");
            }
        }

        [HttpPut("{invoiceId:guid}/payment-status")]
        public async Task<IActionResult> UpdatePaymentStatus([FromRoute] Guid invoiceId, [FromBody] UpdatePaymentStatusRequest request)
        {
            try
            {
                var result = await _billingService.UpdatePaymentStatusAsync(invoiceId, request.Status);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetInvoices()
        {
            var result = await _billingService.GetInvoicesAsync();
            return Ok(result);
        }

        [HttpGet("{invoiceId:guid}")]
        public async Task<IActionResult> GetInvoice([FromRoute] Guid invoiceId)
        {
            var result = await _billingService.GetInvoiceByIdAsync(invoiceId);

            if (result == null)
                return NotFound("Invoice not found.");

            return Ok(result);
        }

        [HttpGet("by-appointment/{appointmentId:guid}")]
        public async Task<IActionResult> GetInvoiceByAppointment(Guid appointmentId)
        {
            var result = await _billingService.GetInvoiceByAppointmentIdAsync(appointmentId);

            if (result == null)
                return NotFound("Invoice not found for appointment.");

            return Ok(result);
        }
    }
}

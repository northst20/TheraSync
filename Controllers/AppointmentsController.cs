using TheraSync.Data;
using TheraSync.DTOs;
using TheraSync.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TheraSync.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(ApplicationDbContext context, ILogger<AppointmentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment(CreateAppointmentRequest request)
        {
            if (request.StartTimeUtc >= request.EndTimeUtc)
                return BadRequest("Start time must be before end time.");

            var patientExists = await _context.Patients.AnyAsync(p => p.Id == request.PatientId);
            var providerExists = await _context.Providers.AnyAsync(p => p.Id == request.ProviderId);

            if (!patientExists) return BadRequest("Patient not found.");
            if (!providerExists) return BadRequest("Provider not found.");

            var hasConflict = await _context.Appointments.AnyAsync(a =>
                a.ProviderId == request.ProviderId &&
                a.Status != AppointmentStatus.Cancelled &&
                request.StartTimeUtc < a.EndTimeUtc &&
                request.EndTimeUtc > a.StartTimeUtc);

            if (hasConflict)
            {
                _logger.LogWarning("Scheduling conflict detected for provider {ProviderId}", request.ProviderId);
                return BadRequest("Provider already has an overlapping appointment.");
            }

            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = request.PatientId,
                ProviderId = request.ProviderId,
                StartTimeUtc = request.StartTimeUtc,
                EndTimeUtc = request.EndTimeUtc,
                Reason = request.Reason,
                Status = AppointmentStatus.Scheduled
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created appointment {AppointmentId}", appointment.Id);

            return Ok(appointment);
        }

        [HttpGet]
        public async Task<IActionResult> GetAppointments()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Provider)
                .Select(a => new AppointmentResponseDto
                {
                    Id = a.Id,
                    StartTimeUtc = a.StartTimeUtc,
                    EndTimeUtc = a.EndTimeUtc,
                    Status = a.Status.ToString(),
                    Reason = a.Reason,
                    PatientId = a.PatientId,
                    PatientName = a.Patient.FirstName + " " + a.Patient.LastName,
                    ProviderId = a.ProviderId,
                    ProviderName = a.Provider.FullName,
                    ProviderSpecialty = a.Provider.Specialty
                })
                .ToListAsync();
            return Ok(appointments);
        }

        [HttpPut("{id:guid}/complete")]
        public async Task<IActionResult> CompleteAppointment(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
                return NotFound();

            if (appointment.Status != AppointmentStatus.Scheduled)
                return BadRequest("Only scheduled appointments can be completed.");

            appointment.Status = AppointmentStatus.Completed;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Completed appointment {AppointmentId}", appointment.Id);

            return Ok(appointment);
        }

         [HttpPut("{id:guid}/cancel")]
         public async Task<IActionResult> CancelAppointment(Guid id)
         {
             var appointment = await _context.Appointments.FindAsync(id);

             if (appointment == null)
                 return NotFound();

             if (appointment.Status != AppointmentStatus.Scheduled)
                 return BadRequest("Only scheduled appointments can be cancelled.");

             appointment.Status = AppointmentStatus.Cancelled;

             await _context.SaveChangesAsync();

             _logger.LogInformation("Cancelled appointment {AppointmentId}", appointment.Id);

             return Ok(appointment);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetAppointmentById(Guid id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Provider)
                .Where(a => a.Id == id)
                .Select(a => new
                {
                    a.Id,
                    a.StartTimeUtc,
                    a.EndTimeUtc,
                    Status = a.Status.ToString(),
                    a.Reason,
                    Patient = new
                    {
                        a.Patient.Id,
                        a.Patient.FirstName,
                        a.Patient.LastName
                    },
                    Provider = new
                    {
                        a.Provider.Id,
                        a.Provider.FullName,
                        a.Provider.Specialty
                    }
                })
                .FirstOrDefaultAsync();

            if (appointment == null)
                return NotFound("Appointment not found.");

            return Ok(appointment);
        }

    }
}

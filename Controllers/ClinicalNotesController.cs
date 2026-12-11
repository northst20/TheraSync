using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheraSync.Data;
using TheraSync.DTOs;
using TheraSync.Models;
using Npgsql;

namespace TheraSync.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicalNotesController : ControllerBase
    {

        private readonly ApplicationDbContext _context;
        private readonly ILogger<ClinicalNotesController> _logger;

        public ClinicalNotesController(ApplicationDbContext context, ILogger<ClinicalNotesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost("{appointmentId:guid}/notes")]
        public async Task<IActionResult> AddNote(Guid appointmentId, CreateClinicalNoteRequest request)
        {
            var appointment = await _context.Appointments
        .Include(a => a.ClinicalNote)
        .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
                return NotFound();

            if (appointment.Status != AppointmentStatus.Completed)
                return BadRequest("Clinical notes can only be added to completed appointments.");

            if (appointment.ClinicalNote != null)
                return BadRequest("A clinical note already exists for this appointment.");

            var note = new ClinicalNote
            {
                Id = Guid.NewGuid(),
                AppointmentId = appointmentId,
                Subjective = request.Subjective,
                Objective = request.Objective,
                Assessment = request.Assessment,
                Plan = request.Plan,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.ClinicalNotes.Add(note);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
            {
                return BadRequest("A clinical note already exists for this appointment.");
            }

            var response = new ClinicalNoteResponseDto
            {
                Id = note.Id,
                AppointmentId = note.AppointmentId,
                Subjective = note.Subjective,
                Objective = note.Objective,
                Assessment = note.Assessment,
                Plan = note.Plan,
                CreatedAtUtc = note.CreatedAtUtc
            };

            return Ok(response);
        }

        [HttpGet("appointment/{appointmentId:guid}")]
        public async Task<IActionResult> GetNoteByAppointment(Guid appointmentId) {
            var note = await _context.ClinicalNotes
        .FirstOrDefaultAsync(n => n.AppointmentId == appointmentId);

            if (note == null)
                return NotFound("No clinical note found for this appointment.");

            var response = new ClinicalNoteResponseDto
            {
                Id = note.Id,
                AppointmentId = note.AppointmentId,
                Subjective = note.Subjective,
                Objective = note.Objective,
                Assessment = note.Assessment,
                Plan = note.Plan,
                CreatedAtUtc = note.CreatedAtUtc
            };

            return Ok(response);
        }

        [HttpGet("{noteId:guid}")]
        public async Task<IActionResult> GetNoteById([FromRoute] Guid noteId)
        {
            var note = await _context.ClinicalNotes
                .Where(n => n.Id == noteId)
                .Select(n => new ClinicalNoteResponseDto
                {
                    Id = n.Id,
                    AppointmentId = n.AppointmentId,
                    Subjective = n.Subjective,
                    Objective = n.Objective,
                    Assessment = n.Assessment,
                    Plan = n.Plan,
                    CreatedAtUtc = n.CreatedAtUtc
                })
        .FirstOrDefaultAsync();

            if (note == null)
                return NotFound("Clinical note not found.");

            return Ok(note);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllNotes()
        {
            var notes = await _context.ClinicalNotes
                .Select(n => new ClinicalNoteResponseDto
                {
                    Id = n.Id,
                    AppointmentId = n.AppointmentId,
                    Subjective = n.Subjective,
                    Objective = n.Objective,
                    Assessment = n.Assessment,
                    Plan = n.Plan,
                    CreatedAtUtc = n.CreatedAtUtc
                })
                .ToListAsync();

            return Ok(notes);
        }

        [HttpPut("{noteId:guid}")]
        public async Task<IActionResult> UpdateNote(Guid noteId, UpdateClinicalNoteRequest request) {
            var note = await _context.ClinicalNotes.FindAsync(noteId);

            if (note == null)
                return NotFound("Clinical note not found.");

            note.Subjective = request.Subjective;
            note.Objective = request.Objective;
            note.Assessment = request.Assessment;
            note.Plan = request.Plan;
            note.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var response = new ClinicalNoteResponseDto
            {
                Id = note.Id,
                AppointmentId = note.AppointmentId,
                Subjective = note.Subjective,
                Objective = note.Objective,
                Assessment = note.Assessment,
                Plan = note.Plan,
                CreatedAtUtc = note.CreatedAtUtc
            };

            return Ok(response);
        }
    }
}

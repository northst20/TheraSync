using TheraSync.Data;
using TheraSync.DTOs;
using TheraSync.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace TheraSync.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PatientsController> _logger;

        public PatientsController(ApplicationDbContext context, ILogger<PatientsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePatient(CreatePatientRequest request)
        {
            if (request.DateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
                return BadRequest("Date of birth cannot be in the future.");

            var firstName = request.FirstName.Trim();
            var lastName = request.LastName.Trim();

            var exists = await _context.Patients.AnyAsync(p =>
                p.FirstName.ToLower() == firstName.ToLower() &&
                p.LastName.ToLower() == lastName.ToLower() &&
                p.DateOfBirth == request.DateOfBirth);

            if (exists)
                return Conflict("A patient with the same first name, last name, and date of birth already exists.");

            var patient = new Patient
            {
                Id = Guid.NewGuid(),
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = request.DateOfBirth,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                InsuranceProvider = request.InsuranceProvider,
                InsurancePolicyNumber = request.InsurancePolicyNumber
            };

            _context.Patients.Add(patient);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
            {
                return Conflict("A patient with this name and date of birth already exists.");
            }

            _logger.LogInformation("Created new patient with ID {PatientId}", patient.Id);
            return Ok(patient);
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var patients = await _context.Patients
                .Select(p => new PatientResponseDto
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    DateOfBirth = p.DateOfBirth,
                    Email = p.Email,
                    PhoneNumber = p.PhoneNumber,
                    InsuranceProvider = p.InsuranceProvider,
                    InsurancePolicyNumber = p.InsurancePolicyNumber
                })
                .ToListAsync();
            return Ok(patients);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPatient(Guid id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return Ok(patient);
        }
    }
}

using TheraSync.Data;
using TheraSync.DTOs;
using TheraSync.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TheraSync.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProvidersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProvidersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProvider(CreateProviderRequest request)
        {
            var provider = new Provider
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName,
                Specialty = request.Specialty,
                Email = request.Email,
                LicenseNumber = request.LicenseNumber
            };

            _context.Providers.Add(provider);
            await _context.SaveChangesAsync();

            return Ok(provider);
        }

        [HttpGet]
        public async Task<IActionResult> GetProviders()
        {
            var providers = await _context.Providers
                .Select(p => new ProviderResponseDto
                {
                    Id = p.Id,
                    FullName = p.FullName,
                    Specialty = p.Specialty,
                    Email = p.Email,
                    LicenseNumber = p.LicenseNumber
                })
                .ToListAsync();

            return Ok(providers);
        }

    }
}

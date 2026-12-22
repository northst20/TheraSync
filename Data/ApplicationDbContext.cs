using TheraSync.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace TheraSync.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Provider> Providers => Set<Provider>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<ClinicalNote> ClinicalNotes => Set<ClinicalNote>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure relationships and constraints if needed

            modelBuilder.Entity<Patient>()
                .HasIndex(p => new {p.FirstName, p.LastName, p.DateOfBirth})
                .IsUnique();

            modelBuilder.Entity<Provider>()
                .HasIndex(p => p.LicenseNumber)
                .IsUnique();

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.ClinicalNote)
                .WithOne(n => n.Appointment)
                .HasForeignKey<ClinicalNote>(n => n.AppointmentId);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Invoice)
                .WithOne(i => i.Appointment)
                .HasForeignKey<Invoice>(i => i.AppointmentId);

            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.ProviderId, a.StartTimeUtc, a.EndTimeUtc });
        }
    }
}

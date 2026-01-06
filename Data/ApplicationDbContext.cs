using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Hospital_Management_System.Models;

namespace Hospital_Management_System.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Patient
            builder.Entity<Patient>(entity =>
            {
                entity.HasIndex(e => e.PatientId).IsUnique();
                entity.HasIndex(e => e.Email);
            });

            // Configure Doctor
            builder.Entity<Doctor>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.LicenseNumber);
            });

            // Configure Appointment
            builder.Entity<Appointment>(entity =>
            {
                entity.HasIndex(e => e.AppointmentNumber).IsUnique();
                entity.HasIndex(e => e.AppointmentDate);
                entity.HasIndex(e => e.Status);
            });

            // Configure MedicalRecord
            builder.Entity<MedicalRecord>(entity =>
            {
                entity.HasIndex(e => e.RecordNumber).IsUnique();
            });

            // Seed Departments
            builder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Emergency", Description = "24/7 Emergency Care Services", IsActive = true, CreatedDate = DateTime.Now },
                new Department { Id = 2, Name = "Cardiology", Description = "Heart and Cardiovascular Care", IsActive = true, CreatedDate = DateTime.Now },
                new Department { Id = 3, Name = "Neurology", Description = "Brain and Nervous System Care", IsActive = true, CreatedDate = DateTime.Now },
                new Department { Id = 4, Name = "Orthopedics", Description = "Bone and Joint Care", IsActive = true, CreatedDate = DateTime.Now },
                new Department { Id = 5, Name = "Pediatrics", Description = "Child Healthcare Services", IsActive = true, CreatedDate = DateTime.Now },
                new Department { Id = 6, Name = "Gynecology", Description = "Women's Health Services", IsActive = true, CreatedDate = DateTime.Now },
                new Department { Id = 7, Name = "Dermatology", Description = "Skin Care Services", IsActive = true, CreatedDate = DateTime.Now },
                new Department { Id = 8, Name = "Ophthalmology", Description = "Eye Care Services", IsActive = true, CreatedDate = DateTime.Now },
                new Department { Id = 9, Name = "ENT", Description = "Ear, Nose and Throat Care", IsActive = true, CreatedDate = DateTime.Now },
                new Department { Id = 10, Name = "General Medicine", Description = "General Healthcare Services", IsActive = true, CreatedDate = DateTime.Now }
            );
        }
    }
}

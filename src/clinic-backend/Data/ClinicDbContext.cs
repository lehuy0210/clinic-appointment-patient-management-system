using Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext()
        {

        }
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           
        }

        public DbSet<Role> Role { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Patient> Patient { get; set; }
        public DbSet<PatientRecord> PatientRecord { get; set; }
        public DbSet<Admin> Admin { get; set; }
        public DbSet<Receptionist> Receptionist { get; set; }
        public DbSet<Specialty> Specialty { get; set; }
        public DbSet<Doctor> Doctor { get; set; }
        public DbSet<TimeSlot> TimeSlot { get; set; }
        public DbSet<Status> Status { get; set; }
        public DbSet<Appointment> Appointment { get; set; }
        public DbSet<ExaminationForm> ExaminationForm { get; set; }
        public DbSet<Prescription> Prescription { get; set; }
        public DbSet<Medicine> Medicine { get; set; }
        public DbSet<PrescriptionDetail> PrescriptionDetail { get; set; }
        public DbSet<SystemLog> SystemLog { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PrescriptionDetail>()
                .HasKey(pd => new { pd.PrescriptionId, pd.MedicineId });
        }
    }
}

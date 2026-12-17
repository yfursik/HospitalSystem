using HospitalSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Infrastructure.Database;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Volání base je nutné, jinak by nefungovaly tabulky ASP.NET Identity
        base.OnModelCreating(builder);

        // 1. Seed rolí pomocí migrace
        builder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = "role-admin", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "1" },
            new IdentityRole { Id = "role-patient", Name = "Patient", NormalizedName = "PATIENT", ConcurrencyStamp = "2" }
        );

        // 2. Seed oddělení pomocí migrace
        builder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Cardiology" },
            new Department { Id = 2, Name = "Neurology" }
        );

        // 3. Seed lékařů pomocí migrace
        builder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, FirstName = "Gregory", LastName = "House", Specialization = "Diagnostician", DepartmentId = 2 },
            new Doctor { Id = 2, FirstName = "John", LastName = "Dorian", Specialization = "Internal Medicine", DepartmentId = 1 }
        );
    }
}
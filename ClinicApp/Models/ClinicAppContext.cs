using System;
using ClinicApp.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Models;

public class ClinicAppContext : IdentityDbContext<IdentityUser>
{
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Doctor> Doctors { get; set; }


    public ClinicAppContext(DbContextOptions<ClinicAppContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Appointment>()
                    .Property(a => a.Status)
                    .HasDefaultValue(AppointmentStatuses.Scheduled.ToString());
        

        modelBuilder.Entity<Appointment>()
                    .HasOne(a => a.Doctor)
                    .WithMany(d => d.Appointments)
                    .OnDelete(DeleteBehavior.Restrict);
        

        modelBuilder.Entity<Doctor>()
                    .HasData([
                       new Doctor { Id = 101, Name = "Wael"}, 
                       new Doctor { Id = 102, Name = "Fahad"},
                       new Doctor { Id = 103, Name = "Sarah"},
                    ]);


        modelBuilder.Entity<IdentityRole>()
                    .HasData([
                       new IdentityRole { Id = "01a278e7-e865-7361-8de8-291f95ec2ef5", Name = AppRoles.APP_ADMIN.ToString(), NormalizedName = AppRoles.APP_ADMIN.ToString(), ConcurrencyStamp = "01a278e7-e865-7361-8de8-291f95ec2ef5" },
                       new IdentityRole { Id = "01a278e7-e865-77f3-8585-164db6bfe87f", Name = AppRoles.DOCTOR.ToString(), NormalizedName = AppRoles.DOCTOR.ToString(), ConcurrencyStamp = "01a278e7-e865-77f3-8585-164db6bfe87f" },
                       new IdentityRole { Id = "01a278e7-e865-716e-8af4-128d4a2741f9", Name = AppRoles.FRONT_OFFICE.ToString(), NormalizedName = AppRoles.FRONT_OFFICE.ToString(), ConcurrencyStamp = "01a278e7-e865-716e-8af4-128d4a2741f9" },
                    ]);
    }
}

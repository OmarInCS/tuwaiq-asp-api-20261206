using System;
using ClinicApp.Helpers;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Models;

public class ClinicAppContext : DbContext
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
    }
}

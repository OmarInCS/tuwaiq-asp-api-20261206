

using ClinicApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Models
{

    public class ClinicAppContext : DbContext
    {
        public DbSet<Appointment> Appointments { get; set; }

        public ClinicAppContext(DbContextOptions<ClinicAppContext> options) : base(options)
        {
            
        }
        
    }
    
}

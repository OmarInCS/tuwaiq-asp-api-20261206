

using System.ComponentModel.DataAnnotations;

namespace ClinicApp.DTOs
{

    public class AppointmentQueryDto
    {
        public int? DoctorId { get; set; }

        public int? PatientId { get; set; }

        public DateTime? ScheduledFrom { get; set; }

        public DateTime? ScheduledTo { get; set; }

        public string? Status { get; set; }

    }
    
}
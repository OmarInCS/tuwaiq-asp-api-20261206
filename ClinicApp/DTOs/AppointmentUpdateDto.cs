

namespace ClinicApp.DTOs
{

    public class AppointmentUpdateDto
    {
        public DateTime? ScheduledAt { get; set; }

        public string? Status { get; set; }
    }
    
}
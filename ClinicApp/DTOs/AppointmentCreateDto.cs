

using ClinicApp.Models;

namespace ClinicApp.DTOs
{

    public class AppointmentCreateDto
    {

        public int DoctorId { get; set; }

        public int PatientId { get; set; }

        public DateTime ScheduledAt { get; set; }


        public Appointment ToModel()
        {
            return new Appointment
            {
                DoctorId = DoctorId,
                PatientId = PatientId,
                ScheduledAt = ScheduledAt,
            };
        }
    }
    
}
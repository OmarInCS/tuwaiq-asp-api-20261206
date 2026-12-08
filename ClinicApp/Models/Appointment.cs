using ClinicApp.DTOs;

namespace ClinicApp.Models
{

    public class Appointment
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }

        public int PatientId { get; set; }

        public DateTime ScheduledAt { get; set; }

        public string Status { get; set; } = "Scheduled";


        public AppointmentReadDto ToReadDto()
        {
            return new AppointmentReadDto
            {
                Id = Id,
                DoctorId = DoctorId,
                PatientId = PatientId,
                ScheduledAt = ScheduledAt,
                Status = Status,
            };
        }
    }
    
}
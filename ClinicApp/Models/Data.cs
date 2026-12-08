

using ClinicApp.Models;

namespace ClinicApp.Models
{

    public class Data
    {
        public static List<Appointment> Appointments { get; set; } = [
            new Appointment
            {
                Id = 1,
                DoctorId = 101,
                PatientId = 1001,
                ScheduledAt = new DateTime(2026, 12, 7, 9, 0, 0),
                Status = "Scheduled"
            },
            new Appointment
            {
                Id = 2,
                DoctorId = 102,
                PatientId = 1002,
                ScheduledAt = new DateTime(2026, 12, 7, 10, 30, 0),
                Status = "Scheduled"
            },
            new Appointment
            {
                Id = 3,
                DoctorId = 101,
                PatientId = 1003,
                ScheduledAt = new DateTime(2026, 12, 5, 14, 0, 0),
                Status = "Completed"
            },
            new Appointment
            {
                Id = 4,
                DoctorId = 103,
                PatientId = 1004,
                ScheduledAt = new DateTime(2026, 12, 6, 11, 15, 0),
                Status = "Cancelled"
            },
            new Appointment
            {
                Id = 5,
                DoctorId = 104,
                PatientId = 1001,
                ScheduledAt = new DateTime(2026, 12, 10, 16, 0, 0),
                Status = "Scheduled"
            },
            new Appointment
            {
                Id = 6,
                DoctorId = 102,
                PatientId = 1005,
                ScheduledAt = new DateTime(2026, 12, 4, 9, 30, 0),
                Status = "No-Show"
            }
        ];
    }
    
}

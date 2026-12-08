using System;
using ClinicApp.DTOs;
using ClinicApp.Models;

namespace ClinicApp.Services;

public class AppointmentService
{

    public AppointmentService()
    {
        
    }

    public List<AppointmentReadDto> GetMany()
    {
        return Data.Appointments.Select(a => a.ToReadDto()).ToList();
    }

    public AppointmentReadDto? GetOne(int id)
    {
        var fromDB = Data.Appointments.SingleOrDefault(a => a.Id == id);

        if (fromDB == null)
        {
            return null;
        }

        return fromDB.ToReadDto();
    }


    public AppointmentReadDto Create(AppointmentCreateDto fromReq)
    {
        var newId = Data.Appointments.Max(a => a.Id) + 1;

        var toDB = fromReq.ToModel();
        toDB.Id = newId;
        toDB.Status = "Scheduled";

        Data.Appointments.Add(toDB);

        return toDB.ToReadDto();
    }


    public AppointmentReadDto? Update(int id, AppointmentUpdateDto fromReq)
    {
        var fromDB = Data.Appointments.SingleOrDefault(a => a.Id == id);

        if (fromDB == null)
        {
            return null;
        }

        
        fromDB.Status = fromReq.Status ?? fromDB.Status;    
        fromDB.ScheduledAt = fromReq.ScheduledAt ?? fromDB.ScheduledAt;

        return fromDB.ToReadDto();
    } 
}

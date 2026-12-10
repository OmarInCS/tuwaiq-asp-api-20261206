using System;
using ClinicApp.DTOs;
using ClinicApp.Models;

namespace ClinicApp.Services;

public class AppointmentService
{
    private readonly ClinicAppContext db;

    public AppointmentService(ClinicAppContext db)
    {
        this.db = db;
    }

    public List<AppointmentReadDto> GetMany()
    {
        return db.Appointments.Select(a => a.ToReadDto()).ToList();
    }

    public AppointmentReadDto? GetOne(int id)
    {
        var fromDB = db.Appointments.SingleOrDefault(a => a.Id == id);

        if (fromDB == null)
        {
            return null;
        }

        return fromDB.ToReadDto();
    }


    public AppointmentReadDto Create(AppointmentCreateDto fromReq)
    {

        var toDB = fromReq.ToModel();
        toDB.Status = "Scheduled";

        db.Appointments.Add(toDB);
        db.SaveChanges();

        return toDB.ToReadDto();
    }


    public AppointmentReadDto? Update(int id, AppointmentUpdateDto fromReq)
    {
        var fromDB = db.Appointments.SingleOrDefault(a => a.Id == id);

        if (fromDB == null)
        {
            return null;
        }

        
        fromDB.Status = fromReq.Status ?? fromDB.Status;    
        fromDB.ScheduledAt = fromReq.ScheduledAt ?? fromDB.ScheduledAt;
        db.SaveChanges();

        return fromDB.ToReadDto();
    } 
}

using ClinicApp.Models;
using Scalar.AspNetCore;
using ClinicApp.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();



app.MapGet("/appointments", () =>
{
    return Data.Appointments.Select(a => a.ToReadDto()).ToList();
});


app.MapGet("/appointments/{id:int}", (int id) =>
{
    var fromDB = Data.Appointments.SingleOrDefault(a => a.Id == id);

    if (fromDB == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(fromDB.ToReadDto());
});


app.MapPost("/appointments", (AppointmentCreateDto fromReq) =>
{
    var newId = Data.Appointments.Max(a => a.Id) + 1;

    var toDB = fromReq.ToModel();
    toDB.Id = newId;
    toDB.Status = "Scheduled";

    Data.Appointments.Add(toDB);


    return Results.Created($"/appointments/{newId}", toDB.ToReadDto());
});


app.MapPatch("/appointments/{id:int}", (int id, AppointmentUpdateDto fromReq) =>
{
    var fromDB = Data.Appointments.SingleOrDefault(a => a.Id == id);

    if (fromDB == null)
    {
        return Results.NotFound();
    }

    
    fromDB.Status = fromReq.Status ?? fromDB.Status;    
    fromDB.ScheduledAt = fromReq.ScheduledAt ?? fromDB.ScheduledAt;

    return Results.Ok(fromDB.ToReadDto());
});


app.Run();



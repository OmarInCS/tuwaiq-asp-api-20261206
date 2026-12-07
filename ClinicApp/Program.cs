using ClinicApp.Models;
using Scalar.AspNetCore;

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
    return Data.Appointments;
});


app.MapGet("/appointments/{id:int}", (int id) =>
{
    var fromDB = Data.Appointments.SingleOrDefault(a => a.Id == id);

    if (fromDB == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(fromDB);
});


app.MapPost("/appointments", (Appointment fromReq) =>
{
    var newId = Data.Appointments.Max(a => a.Id) + 1;

    fromReq.Id = newId;
    fromReq.Status = "Scheduled";

    Data.Appointments.Add(fromReq);


    return Results.Created($"/appointments/{newId}", fromReq);
});


app.MapPatch("/appointments/{id:int}", (int id, Appointment fromReq) =>
{
    var fromDB = Data.Appointments.SingleOrDefault(a => a.Id == id);

    if (fromDB == null)
    {
        return Results.NotFound();
    }

    if (fromReq.Status != "")
    {
        fromDB.Status = fromReq.Status;    
    }
    
    if (fromReq.ScheduledAt != DateTime.MinValue)
    {
        fromDB.ScheduledAt = fromReq.ScheduledAt;
    }

    return Results.Ok(fromDB);
});


app.Run();



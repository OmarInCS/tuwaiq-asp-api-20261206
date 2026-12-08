using ClinicApp.Models;
using Scalar.AspNetCore;
using ClinicApp.DTOs;
using ClinicApp.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// DI Container
builder.Services.AddSingleton<AppointmentService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();



app.MapGet("/appointments", (AppointmentService service) =>
{
    return service.GetMany();
});


app.MapGet("/appointments/{id:int}", (int id, AppointmentService service) =>
{
    var dto = service.GetOne(id);

    if (dto == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(dto);
});


app.MapPost("/appointments", (AppointmentCreateDto fromReq, AppointmentService service) =>
{
    var dto = service.Create(fromReq);
    return Results.Created($"/appointments/{dto.Id}", dto);
});


app.MapPatch("/appointments/{id:int}", (int id, AppointmentUpdateDto fromReq, AppointmentService service) =>
{
    var dto = service.Update(id, fromReq);

    if (dto == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(dto);
});


app.Run();



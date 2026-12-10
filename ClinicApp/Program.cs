using ClinicApp.Models;
using Scalar.AspNetCore;
using ClinicApp.DTOs;
using ClinicApp.Services;
using Microsoft.AspNetCore.Mvc;
using ClinicApp.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.Configure<AppointmentRulesOptions>(
    builder.Configuration.GetSection(AppointmentRulesOptions.SectionName)
);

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

app.MapControllers();


app.Run();


using ClinicApp.Models;
using Scalar.AspNetCore;
using ClinicApp.DTOs;
using ClinicApp.Services;
using Microsoft.AspNetCore.Mvc;
using ClinicApp.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.Configure<AppointmentRuleOptions>(
    builder.Configuration.GetSection(AppointmentRuleOptions.SectionName)
);

var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ClinicAppContext>(
    options => options.UseSqlite(connStr)
);

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
                .AddEntityFrameworkStores<ClinicAppContext>();

// DI Container
builder.Services.AddScoped<AppointmentService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();


await AdminSeeder.SeedAdminUserAsync(app);

app.Run();


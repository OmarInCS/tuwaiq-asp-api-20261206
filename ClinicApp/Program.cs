using ClinicApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();



app.MapGet("/appointments", () =>
{
    return Data.Appointments;
});


app.MapGet("/appointments/{id}", (int id) =>
{
    return Data.Appointments.SingleOrDefault(a => a.Id == id);
});


app.Run();



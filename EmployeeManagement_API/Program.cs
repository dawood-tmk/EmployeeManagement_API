using EmployeeManagement_API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseInMemoryDatabase("EmployeeDB"));

builder.Services.AddCors(Options =>
{
    Options.AddPolicy("MyCors", builder =>
    {
        builder
        .WithOrigins("http:\\localhost:4200")
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});
var app = builder.Build();
app.UseCors("MyCors");

app.MapGet("/", () => "Hello World!");

app.Run();

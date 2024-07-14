using EmployeeManagement_API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseInMemoryDatabase("EmployeeDB"));
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

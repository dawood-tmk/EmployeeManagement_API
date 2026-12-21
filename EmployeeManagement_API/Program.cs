using EmployeeManagement_API.Data;
<<<<<<< HEAD
using EmployeeManagement_API.Repository;
=======
>>>>>>> 4ec859baa93e627aab46d78d4cce636a32056b86
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseInMemoryDatabase("EmployeeDB"));
<<<<<<< HEAD


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddCors(Options =>
{
    Options.AddPolicy("MyCors", builder =>
    {
        builder
        .WithOrigins("http://localhost:4200")
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    //app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
    c.RoutePrefix = string.Empty;  // Set Swagger UI at the app's root
});
}

app.UseCors("MyCors");


app.MapControllers();
//app.MapGet("/", () => "Hello World!");
=======
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
>>>>>>> 4ec859baa93e627aab46d78d4cce636a32056b86

app.Run();

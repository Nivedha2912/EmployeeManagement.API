
using EmployeeManagement.API.Data;
using EmployeeManagement.API.DataAccess;
using EmployeeManagement.API.Repositories;
using EmployeeManagement.API.Services;
using EmployeeManagement.API.DapperRepositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Register Controllers
builder.Services.AddControllers();

// 2. Register Dapper Context and Repository
builder.Services.AddScoped<DapperContext>();
builder.Services.AddScoped<DapperEmployeeRepository>();

// 3. Register Existing Repository and Service
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

// 4. Register PostgreSQL Database for Entity Framework Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// 5. Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 6. Centralized Exception Handling
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            statusCode = 500,
            message = "An unexpected error occurred. Please try again later."
        });
    });
});

// 7. Configure Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 8. HTTPS Redirection
app.UseHttpsRedirection();

// 9. Authorization
app.UseAuthorization();

// 10. Map Controllers
app.MapControllers();

// 11. Run Application
app.Run();





using Microsoft.EntityFrameworkCore;
using WebApplication_WebApi.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Controllers
builder.Services.AddControllers();

// 2. Add Problem Details
builder.Services.AddProblemDetails();

// 3. Get Database Connection String
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "DefaultConnection string is not configured."
    );
}

// 4. Register ApplicationDbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

// 5. Swagger Configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 6. Build Application
var app = builder.Build();

// 7. Global Exception Handling
app.UseExceptionHandler();

// 8. Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 9. HTTPS Redirection
app.UseHttpsRedirection();

// 10. Authorization
app.UseAuthorization();

// 11. Map Controllers
app.MapControllers();

// 12. Run Application
app.Run();

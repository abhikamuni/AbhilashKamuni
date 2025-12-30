using EHRAppointmentBooking.Data;
using Microsoft.EntityFrameworkCore;

// Creates the WebApplication builder
// This sets up configuration, logging, and dependency injection
var builder = WebApplication.CreateBuilder(args);

// Adds support for Razor Pages (used for UI pages)
builder.Services.AddRazorPages();

// Registers the DbContext with dependency injection
// Tells the app to use SQL Server with the connection string from appsettings.json
builder.Services.AddDbContext<EhrDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Builds the application pipeline
var app = builder.Build();

// Checks if the application is NOT running in Development mode
// If true, it enables a global error handling page
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error"); // Redirects to error page
    app.UseHsts(); // Adds HTTP Strict Transport Security for security
}

// Redirects all HTTP requests to HTTPS
app.UseHttpsRedirection();

// Enables serving static files like CSS, JS, images
app.UseStaticFiles();

// Enables routing (maps incoming requests to endpoints)
app.UseRouting();

// Enables authorization (used when authentication is added)
app.UseAuthorization();

// Maps Razor Pages so they can be accessed via URL
app.MapRazorPages();

// Create a scope to access services during application startup
using (var scope = app.Services.CreateScope())
{
    // Get the database context from dependency injection
    var dbContext = scope.ServiceProvider.GetRequiredService<EhrDbContext>();

    // Applies any pending migrations and creates the database if not exists
    // This ensures the database is always up to date
    dbContext.Database.Migrate();
}

// Starts the web application
app.Run();

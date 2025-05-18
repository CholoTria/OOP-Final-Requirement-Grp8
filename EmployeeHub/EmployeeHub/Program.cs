// Program.cs
using EmployeeHub;
using EmployeeHub.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection; // Ensure this is included
using Microsoft.Data.SqlClient; // Ensure this is included for SQL Server support
using Microsoft.EntityFrameworkCore.SqlServer;
using EmployeeHub.Models;
using Microsoft.AspNetCore.Identity; // Add this to resolve the 'UseSqlServer' method

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<EmployeeHubContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<EmployeeHubContext>()
    .AddDefaultTokenProviders();

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add DbContext with proper configuration
builder.Services.AddDbContext<EmployeeHubContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EmployeeDirectoryContext")));

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<EmployeeHubContext>();
        context.Database.EnsureCreated();
        SeedData.Initialize(context); // Pass the context directly
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding the DB.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
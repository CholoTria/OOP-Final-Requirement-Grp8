// Program.cs
using EmployeeDirectory;
using EmployeeDirectory.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection; // Ensure this is included
using Microsoft.Data.SqlClient; // Ensure this is included for SQL Server support
using Microsoft.EntityFrameworkCore.SqlServer; // Add this to resolve the 'UseSqlServer' method

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add DbContext with proper configuration
builder.Services.AddDbContext<EmployeeDirectoryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EmployeeDirectoryContext")));

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<EmployeeDirectoryContext>();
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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employees}/{action=Index}/{id?}");

app.Run();
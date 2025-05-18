// Data/EmployeeDirectoryContext.cs
using EmployeeHub.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmployeeHub.Data
{
    public class EmployeeHubContext : IdentityDbContext<ApplicationUser>
    {
        public EmployeeHubContext(DbContextOptions<EmployeeHubContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public object Employee { get; internal set; }
    }
}
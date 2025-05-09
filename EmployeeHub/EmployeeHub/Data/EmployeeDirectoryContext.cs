// Data/EmployeeDirectoryContext.cs
using EmployeeDirectory.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDirectory.Data
{
    public class EmployeeDirectoryContext : DbContext
    {
        public EmployeeDirectoryContext(DbContextOptions<EmployeeDirectoryContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public object Employee { get; internal set; }
    }
}
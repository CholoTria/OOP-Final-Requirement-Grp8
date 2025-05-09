// Models/SeedData.cs
using EmployeeDirectory.Data;
using EmployeeDirectory.Models;
using System;
using System.Linq;

namespace EmployeeDirectory
{
    public static class SeedData
    {
        public static void Initialize(EmployeeDirectoryContext context)
        {
            if (!context.Employees.Any())
            {
                context.Employees.AddRange(
                    new Employee
                    {
                        FirstName = "John",
                        LastName = "Doe",
                        Department = "IT",
                        Position = "Software Developer",
                        Email = "john.doe@company.com",
                        PhoneNumber = "555-0100",
                        HireDate = DateTime.Parse("2020-01-15"),
                        Salary = 75000.00M
                    },
                    new Employee
                    {
                        FirstName = "Jane",
                        LastName = "Smith",
                        Department = "HR",
                        Position = "HR Manager",
                        Email = "jane.smith@company.com",
                        PhoneNumber = "555-0101",
                        HireDate = DateTime.Parse("2019-05-20"),
                        Salary = 85000.00M
                    },
                    new Employee
                    {
                        FirstName = "Robert",
                        LastName = "Johnson",
                        Department = "Finance",
                        Position = "Accountant",
                        Email = "robert.johnson@company.com",
                        PhoneNumber = "555-0102",
                        HireDate = DateTime.Parse("2021-03-10"),
                        Salary = 65000.00M
                    },
                    new Employee
                    {
                        FirstName = "Emily",
                        LastName = "Williams",
                        Department = "Marketing",
                        Position = "Marketing Specialist",
                        Email = "emily.williams@company.com",
                        PhoneNumber = "555-0103",
                        HireDate = DateTime.Parse("2020-11-01"),
                        Salary = 60000.00M
                    }
                );

                context.SaveChanges();
            }
        }
    }
}
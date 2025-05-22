# ASP.NET Core Identity Project

This project is an ASP.NET Core web application that uses **ASP.NET Identity** for user management (registration, login, etc.). It is built using **Entity Framework Core** for database access.

## 📦 Project Overview

- ASP.NET Core Identity (`AspNetUsers`, `AspNetRoles`, etc.)
- Entity Framework Core with Code-First Migrations
- Razor Pages or MVC (depending on your implementation)
- Local development using **SQL Server LocalDB** (default)

---

## 🚀 Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (version 6 or later)
- Visual Studio 2022 or later (with ASP.NET & Web development workload)
- SQL Server LocalDB (installed with Visual Studio)

---

### 🔧 Setup Instructions

After cloning the project from GitHub:

1. Restore NuGet Packages:

   In Visual Studio:
       Tools > NuGet Package Manager > Package Manager Console

   or via terminal:
       dotnet restore

2. Apply EF Core Migrations:

  This creates the database and required tables (like AspNetUsers):

  Option A – Using Visual Studio (Recommended)
    - Open Package Manager Console
    - Set the Default Project to the one containing your DbContext
    - Run:
        Update-Database

  Option B – Using .NET CLI
    - Navigate to the project folder and run:
        dotnet ef database update 
      # This step is required for the project to work properly. It creates tables like AspNetUsers and applies all migrations.

3. Run the app:
    - Press F5 or use:
        dotnet run

### Common Issues and Fix
1. Error: Invalid object name: 'AspNetUsers'
   Fix: Follow step 2 above to create the necessary tables.

### Contributors:
- Michael Joseph M. Talabo
- Fernando Jr. T. Tria
- Decmar J. Jaclop

# 💧 Saqya - Water Distribution Management System

**Saqya** is a web-based application designed to digitally manage the water distribution process in rural areas, specifically in the southern countryside of Idlib. The system is built using ASP.NET Core MVC and Entity Framework Core, providing a comprehensive admin panel to manage customers, tanks, areas, delivery requests, and driver assignments.

---

## ✅ Features

- Full user authentication and authorization using ASP.NET Identity
- Manage customer, area, and tank records
- Add and track water distribution requests
- Schedule and update delivery tasks
- Generate reports for deliveries and drivers
- Role-based access control for admin and standard users

---

## 🛠️ Tech Stack

| Component          | Technology Used               |
|--------------------|-------------------------------|
| Backend            | ASP.NET Core MVC              |
| Authentication     | ASP.NET Identity              |
| Database           | SQL Server                    |
| ORM                | Entity Framework Core         |
| Frontend Views     | Razor Pages / Bootstrap       |

---

## 📁 Project Structure

```plaintext
Saqya/
├── Controllers/
├── Models/
├── Views/
│   ├── Areas/
│   ├── Customers/
│   ├── Orders/
│   └── Shared/
├── Data/
│   └── ApplicationDbContext.cs
├── wwwroot/
├── appsettings.json
└── Program.cs


===============================================================


## 🧰 Project Requirements

To successfully run the **Saqya - Water Distribution Management System** on your local machine, ensure the following requirements are met:

### ✅ System Requirements:

- Operating System: Windows 10+ or Linux (with .NET support)
- IDE: Visual Studio 2022+ or Visual Studio Code
- .NET SDK: Version 7.0 or 8.0
- SQL Server: 2019 or later (LocalDB is also supported)
- EF Core Tools:
  - Entity Framework Core CLI (for database migrations)

### ✅ Developer Tools:

- Git (for version control)
- Web Browser (Chrome, Edge, Firefox)
- Postman (optional, for API testing)

### ✅ Environment Setup:

- Install Visual Studio with the following workloads:
  - ASP.NET and web development
  - .NET Core cross-platform development
- Install SQL Server Management Studio (SSMS) to manage the database

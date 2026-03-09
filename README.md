# WebApplication4 (College Project)

A simple ASP.NET WebForms web application built for a college project. The project targets .NET Framework 4.7.2 and is intended to demonstrate basic CRUD operations, simple authentication, and administration pages.

## Features

- Admin area with category and product management
- User authentication and password recovery flow
- Example data access and helper utilities in `Models` and `Views`
- Built using Visual Studio and classic ASP.NET WebForms pages (`.aspx` / `.aspx.cs`)

## Prerequisites

- Visual Studio 2022 (Community, Professional, or Enterprise)
- .NET Framework 4.7.2 developer targeting pack
- (Optional) SQL Server / LocalDB if the project uses a SQL database

## Quickstart — Open, Build and Run

1. Clone the repository:

   git clone <repository-url>

2. Open the solution in Visual Studio 2022:

   - Double-click the `.sln` file or use __File > Open > Project/Solution__

3. Restore NuGet packages: __Tools > NuGet Package Manager > Manage NuGet Packages for Solution...__ or build the solution and let Visual Studio restore packages automatically.

4. Update configuration:

   - If the project uses a database, open `Web.config` and update the connection string(s) to point to your SQL Server / LocalDB instance.

5. Set the web project as the startup project, build the solution (__Build > Build Solution__), and run (F5).

## Project Structure (high level)

- `views\admin` — Admin pages (category, products, master pages)
- `Models` — Utility classes and data access helpers
- `Views` — Other UI pages used by the application

Adjust paths and names as needed for your fork.

## Deployment Notes

- The project can be deployed to IIS. Ensure the target server has .NET Framework 4.7.2 installed and a proper application pool configuration.
- Update any production connection strings and secrets before publishing.

## Contributing

This is a college project. If you fork or extend it, please:

- Create a new branch for features or fixes
- Open a clear pull request with a description of the changes

## License

This repository is provided for educational purposes. You may use or adapt it under the MIT License — see `LICENSE` if included or add one when publishing.

---

If you want, I can also add a `CONTRIBUTING.md` and a `.editorconfig` file that matches common C# formatting rules for the project. I detected that the workspace targets .NET Framework 4.7.2 and included that in the setup instructions.

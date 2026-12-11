# HelpDesk Pro — ASP.NET Core MVC

A Visual Studio application for ticket management, task tracking, role-based access, SQL Server and real-time SignalR chat.

## Requirements
- Visual Studio 2022 (17.8 or later) with the .NET 8 SDK
- .NET 8 SDK
- SQL Server LocalDB, SQL Server Express, or SQL Server

## Authors
[Andro Gaprindashvili](https://github.com/AGaprindashvili)

## Open and run
1. Open `HelpDeskPro.csproj` in Visual Studio.
2. Update `ConnectionStrings:DefaultConnection` in `appsettings.json` if you use a different SQL Server instance.
3. Create the first EF Core migration, then apply it.

   **Package Manager Console** (Visual Studio):
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

   **Terminal**:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

   Do this before the first run: startup calls `MigrateAsync()` and expects the migration to exist. The project then seeds roles, starter categories and a development admin account.

## Development admin
- Email: `admin@mail.local`
- Password: `Pass@123456`

## Development user
- Email: `user@mail.local`
- Password: `Pass@123456`

**Immediately change this password and remove the demo credentials from the login page before deployment.** The starter seed creates only the Admin account. Register/management screens and production account provisioning are intentionally left for the next implementation phase.

## Included
- ASP.NET Core Identity authentication and Admin / Agent / User roles
- EF Core SQL Server data model
- Ticket create/list/details and status changes
- Ticket-linked tasks and task status updates
- SignalR ticket chat with server-side ticket access checks
- Responsive Bootstrap dashboard and custom CSS
- Development seed data

![HelpDeskPro](screen.jpg)
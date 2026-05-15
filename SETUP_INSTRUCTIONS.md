# Sabando Ocampo Beach Resort — Setup Instructions

## Prerequisites
- Visual Studio 2022 (Community, Professional, or Enterprise)
- .NET 8 SDK (https://dotnet.microsoft.com/download)
- SQL Server Express or SQL Server (LocalDB is included with Visual Studio)

## Step-by-Step Setup

### 1. Open the Project
1. Extract the ZIP file
2. Open `SabandoOcampoResort.sln` in Visual Studio 2022
3. Wait for NuGet packages to restore automatically

### 2. Configure Database Connection
Open `appsettings.json` and update the connection string if needed:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SabandoOcampoResortDB;Trusted_Connection=True;"
}
```
For SQL Server Express, use:
```
Server=.\\SQLEXPRESS;Database=SabandoOcampoResortDB;Trusted_Connection=True;
```

### 3. Apply Database Migrations
Open **Package Manager Console** (Tools > NuGet Package Manager > Package Manager Console) and run:
```
Add-Migration InitialCreate
Update-Database
```
Or using .NET CLI:
```
dotnet ef migrations add InitialCreate
dotnet ef database update
```
This will create the database and seed default users + 7 sample rooms.

### 4. Run the Application
Press **F5** or click the **Run** button in Visual Studio.

---

## Default Login Credentials
| Role  | Username | Password  |
|-------|----------|-----------|
| Admin | admin    | Admin@123 |
| Staff | staff    | Staff@123 |

---

## System Features
- Dashboard with live statistics
- Customer management (Add, Edit, Delete, View)
- Room & Cottage management (Admin only)
- Booking management with **double-booking prevention**
- Availability checker by date range
- Payment tracking (Cash, GCash, Bank Transfer)
- Daily & Monthly reports with print support
- Role-based access (Admin vs Staff)
- REST API endpoints at `/api/*`

## API Endpoints
| Method | Endpoint                        | Description           |
|--------|--------------------------------|-----------------------|
| POST   | /api/auth/login                | Login                 |
| GET    | /api/customers                 | List customers        |
| POST   | /api/customers                 | Create customer       |
| PUT    | /api/customers/{id}            | Update customer       |
| DELETE | /api/customers/{id}            | Delete customer       |
| GET    | /api/rooms                     | List rooms            |
| POST   | /api/rooms                     | Create room           |
| GET    | /api/bookings                  | List bookings         |
| POST   | /api/bookings                  | Create booking        |
| PUT    | /api/bookings/{id}             | Update booking        |
| GET    | /api/bookings/availability     | Check availability    |
| GET    | /api/reports/daily             | Daily report          |
| GET    | /api/reports/monthly           | Monthly report        |

## Project Structure
```
SabandoOcampoResort/
├── Models/           — Database entities (User, Customer, Room, Booking, Payment)
├── Data/             — ApplicationDbContext (EF Core)
├── Controllers/      — MVC Controllers
│   └── Api/          — Web API Controllers
├── Views/            — Razor Views (Bootstrap 5 UI)
├── ViewModels/       — View-specific models
├── wwwroot/          — Static files (CSS, JS)
└── Program.cs        — App startup & configuration
```

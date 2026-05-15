# Sabando Ocampo Beach Resort — Setup Instructions

## Prerequisites
- Visual Studio 2022 (Community, Professional, or Enterprise)
- .NET 8 SDK (https://dotnet.microsoft.com/download)
- SQL Server Express or SQL Server LocalDB (LocalDB is included with Visual Studio)

---

## Step-by-Step Setup

### 1. Open the Project
1. Extract the ZIP file to a folder (e.g., `C:\Projects\SabandoOcampoResort`)
2. Open `SabandoOcampoResort.sln` in Visual Studio 2022
3. Wait for NuGet packages to restore automatically

### 2. Check Your Connection String
Open `appsettings.json`. The default uses LocalDB (included with Visual Studio):
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SabandoOcampoResortDB;Trusted_Connection=True;"
```

If you use **SQL Server Express**, change it to:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=SabandoOcampoResortDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

### 3. IMPORTANT — Delete Old Database First
If you previously ran `Update-Database` or the app before, an old database may already exist.
Delete it before the first run to avoid conflicts:

1. In Visual Studio: go to **View → SQL Server Object Explorer**
2. Expand **SQL Server → (localdb)\MSSQLLocalDB → Databases**
3. Right-click **SabandoOcampoResortDB** → **Delete** (if it exists)
4. Check "Close existing connections" → click **OK**

### 4. Run the Application
Press **F5** — that's it!

The system automatically:
- Creates the database and all tables
- Seeds 7 sample rooms and cottages
- Creates the default Admin and Staff accounts

---

## Default Login Credentials
| Role  | Username | Password  |
|-------|----------|-----------|
| Admin | `admin`  | `Admin@123` |
| Staff | `staff`  | `Staff@123` |

---

## Troubleshooting

### "Invalid username or password"
The users were not seeded. Fix:
1. Open **SQL Server Object Explorer** (View menu in Visual Studio)
2. Delete the database `SabandoOcampoResortDB`
3. Press **F5** again — it will be recreated fresh with the correct users

### "There is already an object named 'Customers' in the database"
This means you have an old database. Fix: delete the database (see Step 3 above) and run again.

### "Unable to connect to web server"
- Make sure SQL Server or LocalDB is running
- Check the connection string in `appsettings.json` matches your SQL Server setup

---

## System Features
- Dashboard with live statistics
- Customer management (Add, Edit, Delete, View history)
- Room & Cottage management (Admin only)
- Booking management with **automatic double-booking prevention**
- Availability checker by date range
- Payment tracking (Cash, GCash, Bank Transfer)
- Daily & Monthly reports with print support
- Role-based access (Admin vs Staff)
- REST API endpoints at `/api/*`

## Project Structure
```
SabandoOcampoResort/
├── Models/           — Database entities (User, Customer, Room, Booking, Payment)
├── Data/             — ApplicationDbContext + DbSeeder
├── Controllers/      — MVC Controllers
│   └── Api/          — Web API Controllers
├── Views/            — Razor Views (Bootstrap 5 UI)
├── ViewModels/       — View-specific models
├── Properties/       — launchSettings.json (VS launch configuration)
└── Program.cs        — App startup and auto database setup
```

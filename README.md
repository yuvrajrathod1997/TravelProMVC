# TravelPro — ASP.NET Core MVC (No Database)

## ✅ Requirements
- Visual Studio 2022 (any edition including Community)
- .NET 8 SDK (included with VS2022)
- NO SQL Server, NO database setup needed

## 🚀 How to Run

1. Extract the ZIP
2. Open `TravelProMVC.csproj` in Visual Studio 2022
3. Press **F5** or click **Run**
4. Browser opens automatically at `https://localhost:xxxx`
5. Login and start using the system

## 🔐 Login Credentials

| Role  | Username | Password  |
|-------|----------|-----------|
| Admin | `admin`  | `admin123` |
| User  | `user`   | `user123`  |

## 📁 Project Structure

```
TravelProMVC/
├── Controllers/
│   ├── AccountController.cs      Login / Logout
│   ├── DashboardController.cs    Admin Dashboard
│   ├── MasterControllers.cs      Vehicle + Driver + Location CRUD
│   ├── BookingController.cs      Booking CRUD + Reports
│   └── UserController.cs         User: Booking Master + Search Vehicle
├── Models/
│   └── Entities.cs               All model classes (plain C#, no DB)
├── Services/
│   └── DataService.cs            ← ALL DATA LIVES HERE (static lists)
├── ViewModels/
│   └── ViewModels.cs             All ViewModels
├── Views/
│   ├── Account/     Login, AccessDenied
│   ├── Dashboard/   Index
│   ├── Customer/    Index, Create, Edit, Details
│   ├── Vehicle/     Index, Create, Edit
│   ├── Driver/      Index, Create, Edit
│   ├── Location/    Index, Create, Edit
│   ├── Booking/     Index, Create, Edit, Details
│   ├── Report/      DriverSummary, BookingSummary
│   ├── User/        Booking, SearchVehicle
│   └── Shared/      _Layout.cshtml
├── wwwroot/
│   ├── css/site.css
│   └── js/site.js
├── Program.cs                    App startup (no EF, no DB)
└── appsettings.json              Minimal config
```

## 📋 Modules

### Admin Modules
| Module           | URL                       |
|------------------|---------------------------|
| Dashboard        | /Dashboard                |
| Customer Master  | /Customer                 |
| Vehicle Master   | /Vehicle                  |
| Driver Master    | /Driver                   |
| Location Master  | /Location                 |
| Booking Details  | /Booking                  |
| Driver Summary   | /Report/DriverSummary     |
| Booking Summary  | /Report/BookingSummary    |

### User Modules
| Module           | URL                       |
|------------------|---------------------------|
| Booking Master   | /User/Booking             |
| Search Vehicle   | /User/SearchVehicle       |

## ⚙️ How Data Works

All data is stored in `Services/DataService.cs` as **static C# lists**.
- Pre-loaded with sample data (6 customers, 6 vehicles, 5 drivers, 8 locations, 6 bookings)
- Add / Edit / Delete works during the session
- Data resets when the app restarts (by design — no database needed)

## 🔗 To Add a Real Database Later
Replace `DataService.cs` with Entity Framework Core + SQL Server/SQLite.
All controllers already follow the service pattern, so the switch is straightforward.

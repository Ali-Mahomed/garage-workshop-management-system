# Garage Workshop Management System

A Windows Forms desktop application built in Visual C# (.NET Framework) for managing a garage workshop's day-to-day operations.

## Features
- Secure login screen with validation
- Dashboard navigation to all modules
- Customer and vehicle management (add, update, delete, view)
- Repair job tracking with status management
- Automatic job total calculation (labour + parts)
- Spare parts inventory management with restock support
- Lightweight CSV file persistence for all records

## Technologies Used
- Visual Studio 2022
- Visual C#
- Windows Forms App (.NET Framework 4.8)
- CSV/text file persistence (no external database)

## Default Login Details
- Username: `admin`
- Password: `1234`

## How to Open and Run (Visual Studio 2022)
1. Open Visual Studio 2022.
2. Click **Open a project or solution**.
3. Select `GarageWorkshopManagementSystem.sln`.
4. Build the solution (`Ctrl+Shift+B`).
5. Run the application (`F5`).

## Project Structure
- `GarageWorkshopManagementSystem.sln`
- `GarageWorkshopManagementSystem.csproj`
- `Program.cs`
- `AppData.cs`
- `Customer.cs`
- `Part.cs`
- `RepairJob.cs`
- `LoginForm.cs` + `LoginForm.Designer.cs`
- `DashboardForm.cs` + `DashboardForm.Designer.cs`
- `CustomerForm.cs` + `CustomerForm.Designer.cs`
- `InventoryForm.cs` + `InventoryForm.Designer.cs`
- `JobForm.cs` + `JobForm.Designer.cs`
- `Data/customers.csv`
- `Data/parts.csv`
- `Data/jobs.csv`
- `docs/assignment-notes.md`
- `docs/flowchart-process.md`
- `docs/login-details.md`

## Forms Included
- Login Form
- Dashboard Form
- Customer Management Form
- Inventory Management Form
- Job Tracking Form

## Course Concepts Demonstrated
- Variables (`string`, `int`, `decimal`, `bool`)
- Data validation before CRUD operations
- Exception handling with `try-catch`
- Decision structures (`if/else` and `switch`)
- Repetition structures (`for` and `foreach`)
- Reusable methods (validation, calculations, refresh, clear, stock update)
- Multi-form navigation and user flow

## Notes for Examiner
- This project is intentionally designed to be beginner-to-intermediate level and easy to run.
- Data is saved to CSV files in the `Data` folder.
- If CSV files do not exist in output, they are generated with sample data at first run.
- No external dependencies or advanced frameworks are required.

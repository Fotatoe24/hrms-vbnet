# HRMS (VB.NET)

A small human resources management system for Windows: employee records, payroll and reports.

Built with VB.NET (Windows Forms, .NET Framework 4.5.2) and SQL Server LocalDB.

## Features

- User login and user accounts
- Employee records: add, edit and remove
- Payroll
- Reports

## Requirements

- Windows
- Visual Studio 2015 or later, with Visual Basic
- .NET Framework 4.5.2
- SQL Server Express LocalDB (`(LocalDB)\MSSQLLocalDB`), which comes with Visual Studio

## Running it

1. Open `HRMS.sln` in Visual Studio.
2. Add the database: the app attaches `bin\Debug\database\projectDB.mdf` when it starts. **It is not included in this repo** because it may hold real records, so you need your own copy of it.
3. Press **F5**.

## Project structure

| File | Purpose |
|---|---|
| `loginForm.vb`, `uservb.vb` | Login and user accounts |
| `Employee.vb` | Employee records |
| `pay_roll.vb` | Payroll |
| `report.vb` | Reports |
| `connection.vb` | Database connection string |

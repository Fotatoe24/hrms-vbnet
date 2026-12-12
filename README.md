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
2. Create the database. The app attaches `bin\Debug\database\projectDB.mdf` when it starts. That file isn't in this repo because it may hold real records, so build an empty one from [`database/schema.sql`](database/schema.sql). Run these in a Command Prompt from the repo folder (the one with `HRMS.sln`). The first one creates `bin\Debug\database` if it's missing:
   ```
   mkdir "HRMS\bin\Debug\database"
   sqlcmd -b -S "(localdb)\MSSQLLocalDB" -Q "CREATE DATABASE HRMS_setup ON (NAME=projectDB, FILENAME='%CD%\HRMS\bin\Debug\database\projectDB.mdf') LOG ON (NAME=projectDB_log, FILENAME='%CD%\HRMS\bin\Debug\database\projectDB_log.ldf')"
   sqlcmd -S "(localdb)\MSSQLLocalDB" -b -I -d HRMS_setup -i database\schema.sql
   sqlcmd -b -S "(localdb)\MSSQLLocalDB" -Q "EXEC sp_detach_db 'HRMS_setup'"
   ```
   If a command shows an error, stop there and don't run the rest. The last command detaches the database so the app can attach the file itself.
3. Press **F5** and sign in with user ID `admin` and password `admin123`, which `schema.sql` creates. Change that password before real use.

## Project structure

| File | Purpose |
|---|---|
| `loginForm.vb`, `uservb.vb` | Login and user accounts |
| `Employee.vb` | Employee records |
| `pay_roll.vb` | Payroll |
| `report.vb` | Reports |
| `connection.vb` | Database connection string |

-- HRMS database schema (SQL Server)
-- Table structure only: no real records are included.
--
-- To use it: create an empty database, for example in SQL Server Object Explorer
-- in Visual Studio, run this script against it, then attach or copy the result
-- to bin\Debug\database\projectDB.mdf, which is where the app looks for it.

CREATE TABLE [dbo].[userinfo_tb] (
    [Id] nvarchar(50) NOT NULL,
    [name] nvarchar(50) NULL,
    [address] nvarchar(50) NULL,
    [city] nvarchar(50) NULL,
    [age] nvarchar(50) NULL,
    [sex] nvarchar(50) NULL,
    [password] nvarchar(50) NULL
);
GO

CREATE TABLE [dbo].[employee_tb] (
    [employee_id] nvarchar(50) NOT NULL,
    [name] nvarchar(100) NOT NULL,
    [address] nvarchar(200) NULL,
    [city] nvarchar(100) NULL,
    [age] int NULL,
    [sex] nvarchar(10) NULL,
    [date_hired] nvarchar(50) NULL,
    [job_title] nvarchar(100) NULL,
    [department] nvarchar(100) NULL,
    [rate_per_day] decimal(10,2) NULL,
    [rate_per_hour] decimal(10,2) NULL,
    CONSTRAINT [PK_employee_tb] PRIMARY KEY ([employee_id])
);
GO

CREATE TABLE [dbo].[payroll_tb] (
    [payroll_id] int IDENTITY(1,1) NOT NULL,
    [employee_id] nvarchar(50) NULL,
    [pay_period_start] date NULL,
    [pay_period_end] date NULL,
    [total_days_worked] float NULL,
    [overtime_hours] float NULL,
    [holiday_days] float NULL,
    [gross_income] float NULL,
    [sss] float NULL,
    [philhealth] float NULL,
    [pagibig] float NULL,
    [total_deductions] float NULL,
    [net_income] float NULL,
    [date_generated] datetime NULL DEFAULT (getdate()),
    CONSTRAINT [PK_payroll_tb] PRIMARY KEY ([payroll_id])
);
GO


-- Sample login so you can sign in on first run: user ID "admin", password "admin123".
-- Change or delete it before real use.
INSERT INTO [dbo].[userinfo_tb] ([Id], [name], [address], [city], [age], [sex], [password])
VALUES (N'admin', N'Administrator', N'', N'', N'', N'', N'admin123');
GO

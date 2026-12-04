-- EmployeeManagementDB schema
-- Run this script in SSMS (or via sqlcmd) against your SQL Server instance.

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'EmployeeManagementDB')
BEGIN
    CREATE DATABASE EmployeeManagementDB;
END
GO

USE EmployeeManagementDB;
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'tbl_users') AND type = N'U')
BEGIN
    CREATE TABLE tbl_users (
        UserID   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Username NVARCHAR(100)     NOT NULL,
        Password NVARCHAR(100)     NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Emp_details') AND type = N'U')
BEGIN
    CREATE TABLE Emp_details (
        EmpId      NVARCHAR(20)  NOT NULL PRIMARY KEY,
        EmpName    NVARCHAR(100) NOT NULL,
        EmpAge     NVARCHAR(10)  NULL,
        EmpContact NVARCHAR(20)  NULL,
        EmpGender  NVARCHAR(10)  NULL
    );
END
GO

-- Run once on each computer (LocalDB or SQL Server). No default users are created:
-- the first account is made in the app with "Create account".
IF DB_ID('CapstoneDb') IS NULL CREATE DATABASE CapstoneDb;
GO
USE CapstoneDb;
GO
IF OBJECT_ID('dbo.Users') IS NULL
CREATE TABLE dbo.Users (
    UserId   INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50)  NOT NULL UNIQUE,
    Salt     VARBINARY(16) NOT NULL,
    Hash     VARBINARY(32) NOT NULL,
    Created  DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);
IF OBJECT_ID('dbo.Students') IS NULL
CREATE TABLE dbo.Students (
    StudentId INT IDENTITY PRIMARY KEY,
    FullName  NVARCHAR(100) NOT NULL,
    Course    NVARCHAR(50)  NOT NULL,
    YearLevel INT           NOT NULL CHECK (YearLevel BETWEEN 1 AND 6)
);
GO

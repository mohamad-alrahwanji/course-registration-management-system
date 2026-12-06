CREATE DATABASE CourseRegistrationDB;
GO

USE CourseRegistrationDB;
GO

CREATE TABLE Users
(
Id INT IDENTITY(1,1) PRIMARY KEY,
Username NVARCHAR(50) NOT NULL UNIQUE,
PasswordHash NVARCHAR(255) NOT NULL,
FullName NVARCHAR(100) NOT NULL,
Role NVARCHAR(20) NOT NULL
	CHECK (Role IN ('Administrator', 'Student')),
IsActive BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Students
(
Id INT IDENTITY(1,1) PRIMARY KEY,
UserId INT NOT NULL UNIQUE REFERENCES Users(Id),
StudentNumber Char(10) NOT NULL UNIQUE 
	CHECK (StudentNumber Like '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
Email NVARCHAR(100) NOT NULL UNIQUE,
Phone VARCHAR(20) NOT NULL
);
GO

CREATE TABLE Courses
(
Id INT IDENTITY(1,1) PRIMARY KEY,
CourseCode Char(5) UNIQUE NOT NULL CHECK(CourseCode Like '[A-Z][A-Z][0-9][0-9][0-9]'),
CourseName NVARCHAR(100) NOT NULL UNIQUE,
CreditHours INT NOT NULL CHECK(CreditHours BETWEEN 0 AND 15),
Description NVARCHAR(255),
IsActive BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Classes
(
Id INT IDENTITY(1,1) PRIMARY KEY,
CourseId INT NOT NULL REFERENCES Courses(Id),
ClassName NVARCHAR(50) NOT NULL,
Instructor NVARCHAR(50) NOT NULL,
Capacity INT NOT NULL CHECK(Capacity > 0),
StartDate DATE NOT NULL,
EndDate DATE NOT NULL,
Schedule NVARCHAR(50) NOT NULL,
IsActive BIT NOT NULL DEFAULT 1,

CONSTRAINT Ck_Classes_DateValidity CHECK(EndDate > StartDate)
);
GO

CREATE TABLE Registrations
(
Id INT IDENTITY(1,1) PRIMARY KEY,
StudentId INT NOT NULL REFERENCES Students(Id),
ClassId INT NOT NULL REFERENCES Classes(Id),
RegistrationDate DATE NOT NULL DEFAULT CAST(GetDate() as DATE),
Status NVARCHAR(20) NOT NULL DEFAULT 'Active' CHECK(Status IN ('Active', 'Cancelled')),
);
GO

CREATE UNIQUE INDEX UX_Registrations_StudentClass_Active
ON Registrations(StudentId, ClassId)
WHERE Status = 'Active';
GO

CREATE TABLE Flag
(
    FlagNo NVARCHAR(50) PRIMARY KEY,
    Description NVARCHAR(255) NOT NULL
);
GO
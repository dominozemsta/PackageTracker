CREATE DATABASE PackageTrackerDB;
GO
USE PackageTrackerDB;
GO

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Address NVARCHAR(255),
    CreatedAt DATETIME2 DEFAULT GETDATE()
);

CREATE TABLE CarrierServices (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL,
    Description NVARCHAR(250),
    Price DECIMAL(18, 2) NOT NULL
);

CREATE TABLE Carriers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    PhoneNumber NVARCHAR(20),
    IsActive BIT DEFAULT 1
);

CREATE TABLE CarrierSupportedServices (
    CarrierId INT NOT NULL,
    ServiceId INT NOT NULL,
    PRIMARY KEY (CarrierId, ServiceId),
    FOREIGN KEY (CarrierId) REFERENCES Carriers(Id),
    FOREIGN KEY (ServiceId) REFERENCES CarrierServices(Id)
);

CREATE TABLE PackageStatuses (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE Packages (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TrackingNumber NVARCHAR(100) UNIQUE NOT NULL,
    StatusId INT NOT NULL,
    Weight FLOAT,
    Length FLOAT,
    Width FLOAT,
    Height FLOAT,
    RecipientAddress NVARCHAR(255) NOT NULL,
    SenderAddress NVARCHAR(255) NOT NULL,
    CarrierId INT NOT NULL,
    UserId INT NOT NULL,
    ServiceType NVARCHAR(50),
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    UpdatedAt DATETIME2,
    FOREIGN KEY (StatusId) REFERENCES PackageStatuses(Id),
    FOREIGN KEY (CarrierId) REFERENCES Carriers(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

CREATE TABLE PackageStatusHistory (
    Id INT PRIMARY KEY IDENTITY(1,1),
    PackageId INT NOT NULL,
    StatusId INT NOT NULL,
    Timestamp DATETIME2 DEFAULT GETDATE(),
    Notes NVARCHAR(MAX),
    FOREIGN KEY (PackageId) REFERENCES Packages(Id),
    FOREIGN KEY (StatusId) REFERENCES PackageStatuses(Id)
);
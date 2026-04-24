-- =======================================================
-- Database Design for Transport Management System
-- =======================================================

-- CREATE DATABASE TransportDB;
-- GO
-- USE TransportDB;
-- GO

-- =======================================================
-- 1. TABLES & RELATIONSHIPS
-- =======================================================

CREATE TABLE Offices (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Address NVARCHAR(255),
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Manager NVARCHAR(100),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Email NVARCHAR(100),
    FullName NVARCHAR(100) NOT NULL,
    Role INT DEFAULT 1, -- 0: Admin, 1: User
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE Buses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PlateNumber NVARCHAR(20) UNIQUE NOT NULL,
    Model NVARCHAR(50),
    Brand NVARCHAR(50),
    Year INT,
    Capacity INT,
    Status INT DEFAULT 0, -- 0: Active, 1: Maintenance, 2: OutOfService
    AssignedDriverId INT NULL,
    LastMaintenanceDate DATETIME,
    OfficeId INT NOT NULL,
    Notes NVARCHAR(MAX),
    TotalTrips INT DEFAULT 0,
    TotalRevenue FLOAT DEFAULT 0,
    FOREIGN KEY (OfficeId) REFERENCES Offices(Id)
);

CREATE TABLE Drivers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    NationalId NVARCHAR(20) UNIQUE NOT NULL,
    LicenseNumber NVARCHAR(50) UNIQUE NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    BirthDate DATE,
    HireDate DATE DEFAULT GETDATE(),
    Status INT DEFAULT 0, -- 0: Active, 1: OnLeave, 2: Inactive
    AssignedBusId INT NULL,
    OfficeId INT NOT NULL,
    TotalTrips INT DEFAULT 0,
    Rating FLOAT DEFAULT 5.0,
    Notes NVARCHAR(MAX),
    FOREIGN KEY (OfficeId) REFERENCES Offices(Id),
    FOREIGN KEY (AssignedBusId) REFERENCES Buses(Id)
);

-- Update Buses to link to Drivers
ALTER TABLE Buses ADD CONSTRAINT FK_Buses_Drivers FOREIGN KEY (AssignedDriverId) REFERENCES Drivers(Id);

CREATE TABLE Routes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Code NVARCHAR(20) UNIQUE NOT NULL,
    StartStation NVARCHAR(100),
    EndStation NVARCHAR(100),
    Distance FLOAT,
    EstimatedDuration INT, -- in minutes
    BasePrice FLOAT,
    IsActive BIT DEFAULT 1,
    TotalTrips INT DEFAULT 0,
    TotalRevenue FLOAT DEFAULT 0
);

CREATE TABLE Stations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Address NVARCHAR(255),
    RouteId INT NOT NULL,
    OrderInRoute INT NOT NULL,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (RouteId) REFERENCES Routes(Id)
);

CREATE TABLE Schedules (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RouteId INT NOT NULL,
    BusId INT NOT NULL,
    DriverId INT NOT NULL,
    DepartureTime TIME,
    ArrivalTime TIME,
    OperatingDays NVARCHAR(50), -- e.g., '1,2,3,4,5'
    IsActive BIT DEFAULT 1,
    ValidFrom DATE,
    ValidTo DATE,
    FOREIGN KEY (RouteId) REFERENCES Routes(Id),
    FOREIGN KEY (BusId) REFERENCES Buses(Id),
    FOREIGN KEY (DriverId) REFERENCES Drivers(Id)
);

CREATE TABLE Trips (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RouteId INT NOT NULL,
    BusId INT NOT NULL,
    DriverId INT NOT NULL,
    DepartureTime DATETIME,
    ArrivalTime DATETIME NULL,
    Status INT DEFAULT 0, -- 0: Scheduled, 1: InProgress, 2: Completed, 3: Cancelled
    PassengerCount INT DEFAULT 0,
    Revenue FLOAT DEFAULT 0,
    Notes NVARCHAR(MAX),
    FOREIGN KEY (RouteId) REFERENCES Routes(Id),
    FOREIGN KEY (BusId) REFERENCES Buses(Id),
    FOREIGN KEY (DriverId) REFERENCES Drivers(Id)
);

CREATE TABLE Tickets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TicketNumber NVARCHAR(50) UNIQUE NOT NULL,
    Type INT DEFAULT 0, -- 0: Single, 1: Monthly, 2: Weekly, 3: Student, 4: Senior
    RouteId INT NOT NULL,
    Price FLOAT NOT NULL,
    IssuedAt DATETIME DEFAULT GETDATE(),
    ValidUntil DATETIME NULL,
    PassengerName NVARCHAR(100),
    IsUsed BIT DEFAULT 0,
    FOREIGN KEY (RouteId) REFERENCES Routes(Id)
);

CREATE TABLE Notifications (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100),
    Message NVARCHAR(MAX),
    IsRead BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    Type NVARCHAR(20) DEFAULT 'info'
);

GO

-- =======================================================
-- 2. INDEXES
-- =======================================================
CREATE NONCLUSTERED INDEX IX_Buses_PlateNumber ON Buses(PlateNumber);
CREATE NONCLUSTERED INDEX IX_Drivers_NationalId ON Drivers(NationalId);
CREATE NONCLUSTERED INDEX IX_Trips_DepartureTime ON Trips(DepartureTime);
CREATE NONCLUSTERED INDEX IX_Tickets_TicketNumber ON Tickets(TicketNumber);
GO

-- =======================================================
-- 3. VIEWS
-- =======================================================
CREATE VIEW vw_ActiveBuses AS
SELECT b.Id, b.PlateNumber, b.Brand, b.Model, b.Capacity, 
       o.Name AS OfficeName, d.FullName AS DriverName
FROM Buses b
LEFT JOIN Offices o ON b.OfficeId = o.Id
LEFT JOIN Drivers d ON b.AssignedDriverId = d.Id
WHERE b.Status = 0;
GO

CREATE VIEW vw_TripDetails AS
SELECT t.Id, r.Name AS RouteName, b.PlateNumber AS BusPlate, 
       d.FullName AS DriverName, t.DepartureTime, t.ArrivalTime, 
       t.Status, t.PassengerCount, t.Revenue
FROM Trips t
INNER JOIN Routes r ON t.RouteId = r.Id
INNER JOIN Buses b ON t.BusId = b.Id
INNER JOIN Drivers d ON t.DriverId = d.Id;
GO

-- =======================================================
-- 4. FUNCTIONS
-- =======================================================
CREATE FUNCTION fn_GetTotalRevenueByRoute (@RouteId INT)
RETURNS FLOAT
AS
BEGIN
    DECLARE @Total FLOAT;
    SELECT @Total = ISNULL(SUM(Revenue), 0) FROM Trips WHERE RouteId = @RouteId AND Status = 2; -- Completed
    RETURN @Total;
END;
GO

CREATE FUNCTION fn_GetActiveDriversCount ()
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;
    SELECT @Count = COUNT(Id) FROM Drivers WHERE Status = 0; -- Active
    RETURN @Count;
END;
GO

-- =======================================================
-- 5. TRIGGERS
-- =======================================================
CREATE TRIGGER trg_UpdateBusAndDriverTrips
ON Trips
AFTER UPDATE
AS
BEGIN
    -- Only update when trip status is changed to Completed (2)
    IF EXISTS (SELECT 1 FROM inserted i INNER JOIN deleted d ON i.Id = d.Id WHERE i.Status = 2 AND d.Status <> 2)
    BEGIN
        -- Update Buses
        UPDATE b
        SET b.TotalTrips = b.TotalTrips + 1,
            b.TotalRevenue = b.TotalRevenue + i.Revenue
        FROM Buses b
        INNER JOIN inserted i ON b.Id = i.BusId
        WHERE i.Status = 2;

        -- Update Drivers
        UPDATE d
        SET d.TotalTrips = d.TotalTrips + 1
        FROM Drivers d
        INNER JOIN inserted i ON d.Id = i.DriverId
        WHERE i.Status = 2;
        
        -- Update Routes
        UPDATE r
        SET r.TotalTrips = r.TotalTrips + 1,
            r.TotalRevenue = r.TotalRevenue + i.Revenue
        FROM Routes r
        INNER JOIN inserted i ON r.Id = i.RouteId
        WHERE i.Status = 2;
    END
END;
GO

-- =======================================================
-- 6. STORED PROCEDURES
-- =======================================================
CREATE PROCEDURE sp_AddTrip
    @RouteId INT,
    @BusId INT,
    @DriverId INT,
    @DepartureTime DATETIME,
    @Status INT
AS
BEGIN
    INSERT INTO Trips (RouteId, BusId, DriverId, DepartureTime, Status)
    VALUES (@RouteId, @BusId, @DriverId, @DepartureTime, @Status);
    
    SELECT SCOPE_IDENTITY() AS TripId;
END;
GO

CREATE PROCEDURE sp_GetDashboardStats
AS
BEGIN
    DECLARE @TotalBuses INT, @ActiveBuses INT;
    DECLARE @TotalDrivers INT, @ActiveDrivers INT;
    DECLARE @TotalTripsToday INT, @TotalTripsMonth INT;
    DECLARE @RevenueToday FLOAT, @RevenueMonth FLOAT;
    
    SELECT @TotalBuses = COUNT(*) FROM Buses;
    SELECT @ActiveBuses = COUNT(*) FROM Buses WHERE Status = 0;
    
    SELECT @TotalDrivers = COUNT(*) FROM Drivers;
    SELECT @ActiveDrivers = COUNT(*) FROM Drivers WHERE Status = 0;
    
    SELECT @TotalTripsToday = COUNT(*) FROM Trips WHERE CONVERT(DATE, DepartureTime) = CONVERT(DATE, GETDATE());
    SELECT @TotalTripsMonth = COUNT(*) FROM Trips WHERE MONTH(DepartureTime) = MONTH(GETDATE()) AND YEAR(DepartureTime) = YEAR(GETDATE());
    
    SELECT @RevenueToday = ISNULL(SUM(Revenue), 0) FROM Trips WHERE CONVERT(DATE, DepartureTime) = CONVERT(DATE, GETDATE()) AND Status = 2;
    SELECT @RevenueMonth = ISNULL(SUM(Revenue), 0) FROM Trips WHERE MONTH(DepartureTime) = MONTH(GETDATE()) AND YEAR(DepartureTime) = YEAR(GETDATE()) AND Status = 2;

    SELECT 
        @TotalBuses AS TotalBuses,
        @ActiveBuses AS ActiveBuses,
        @TotalDrivers AS TotalDrivers,
        @ActiveDrivers AS ActiveDrivers,
        @TotalTripsToday AS TotalTripsToday,
        @TotalTripsMonth AS TotalTripsMonth,
        @RevenueToday AS TotalRevenueToday,
        @RevenueMonth AS TotalRevenueMonth;
END;
GO

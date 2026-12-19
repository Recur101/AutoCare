/*
  AutoCare Database Script (SQL Server / SSMS 22)
  Based on AutoCare-main/Database/AutoCareDB.sql with:
    - Missing Admin UI columns added: Users.IsActive, Parts.Description, Parts.ReorderLevel
    - Fixed dbo.vw_AutoCareJobReport view column names
    - Complete sample data matching the AutoCare Admin screenshots
    - Sample account password (BCrypt hash from AUTOCARE_extra): AutoCare123
*/

IF DB_ID(N'AutoCareDB') IS NULL
    CREATE DATABASE AutoCareDB;
GO

USE AutoCareDB;
GO

-- 1. Users (Admins, Mechanics, Customers)
IF OBJECT_ID('dbo.Users', 'U') IS NULL
CREATE TABLE dbo.Users (
    UserID         INT IDENTITY(1,1) PRIMARY KEY,
    FullName       NVARCHAR(100) NOT NULL,
    Email          NVARCHAR(256) NOT NULL UNIQUE,
    Phone          NVARCHAR(20)  NOT NULL,
    Address        NVARCHAR(250) NOT NULL,
    PasswordHash   NVARCHAR(500) NOT NULL,
    Role           NVARCHAR(20)  NOT NULL CONSTRAINT DF_Users_Role DEFAULT 'CUSTOMER',
    Specialization NVARCHAR(100) NULL,
    Experience     NVARCHAR(50)  NULL,
    Availability   NVARCHAR(20)  NOT NULL CONSTRAINT DF_Users_Availability DEFAULT 'AVAILABLE',
    IsActive       BIT           NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
    CreatedAt      DATETIME2     NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Users_Role CHECK (Role IN ('ADMIN', 'MECHANIC', 'CUSTOMER')),
    CONSTRAINT CK_Users_Availability CHECK (Availability IN ('AVAILABLE', 'BUSY', 'ON_LEAVE'))
);
GO

-- Upgrade databases created by earlier AutoCare script versions.
IF COL_LENGTH('dbo.Users', 'IsActive') IS NULL
    ALTER TABLE dbo.Users ADD IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive_Upgrade DEFAULT 1 WITH VALUES;
GO
IF COL_LENGTH('dbo.Parts', 'Description') IS NULL
    ALTER TABLE dbo.Parts ADD Description NVARCHAR(250) NULL;
GO
IF COL_LENGTH('dbo.Parts', 'ReorderLevel') IS NULL
    ALTER TABLE dbo.Parts ADD ReorderLevel INT NOT NULL CONSTRAINT DF_Parts_ReorderLevel_Upgrade DEFAULT 5 WITH VALUES;
GO

-- 2. Vehicles
IF OBJECT_ID('dbo.Vehicles', 'U') IS NULL
CREATE TABLE dbo.Vehicles (
    VehicleID    INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID   INT          NOT NULL,
    Registration NVARCHAR(30) NOT NULL UNIQUE,
    VehicleType  NVARCHAR(30) NOT NULL,
    Brand        NVARCHAR(60) NOT NULL,
    Model        NVARCHAR(60) NOT NULL,
    VehicleYear  INT          NOT NULL,
    CreatedAt    DATETIME2    NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Vehicles_Users FOREIGN KEY (CustomerID) REFERENCES dbo.Users(UserID)
);
GO

-- 3. Services
IF OBJECT_ID('dbo.Services', 'U') IS NULL
CREATE TABLE dbo.Services (
    ServiceID     INT IDENTITY(1,1) PRIMARY KEY,
    ServiceName   NVARCHAR(100) NOT NULL UNIQUE,
    Description   NVARCHAR(500) NULL,
    EstimatedTime NVARCHAR(50)  NULL,
    Price         DECIMAL(12,2) NOT NULL CHECK (Price >= 0),
    IsActive      BIT           NOT NULL DEFAULT 1
);
GO

-- 4. Jobs
IF OBJECT_ID('dbo.Jobs', 'U') IS NULL
CREATE TABLE dbo.Jobs (
    JobID              INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID         INT            NOT NULL,
    VehicleID          INT            NOT NULL,
    ServiceID          INT            NOT NULL,
    MechanicID         INT            NULL,
    ProblemDescription NVARCHAR(1000) NULL,
    Status             NVARCHAR(20)   NOT NULL DEFAULT 'PENDING',
    RequestedAt        DATETIME2      NOT NULL DEFAULT SYSDATETIME(),
    AssignedAt         DATETIME2      NULL,
    FinishedAt         DATETIME2      NULL,
    ServicePrice       DECIMAL(12,2)  NOT NULL,
    TotalAmount        DECIMAL(12,2)  NOT NULL DEFAULT 0,
    CONSTRAINT FK_Jobs_Customer FOREIGN KEY (CustomerID) REFERENCES dbo.Users(UserID),
    CONSTRAINT FK_Jobs_Vehicle  FOREIGN KEY (VehicleID)  REFERENCES dbo.Vehicles(VehicleID),
    CONSTRAINT FK_Jobs_Service  FOREIGN KEY (ServiceID)  REFERENCES dbo.Services(ServiceID),
    CONSTRAINT FK_Jobs_Mechanic FOREIGN KEY (MechanicID) REFERENCES dbo.Users(UserID),
    CONSTRAINT CK_Jobs_Status CHECK (Status IN ('PENDING', 'ASSIGNED', 'IN_PROGRESS', 'COMPLETED', 'PAID', 'CANCELLED'))
);
GO

-- 5. Spare Parts
IF OBJECT_ID('dbo.Parts', 'U') IS NULL
CREATE TABLE dbo.Parts (
    PartID       INT IDENTITY(1,1) PRIMARY KEY,
    PartName     NVARCHAR(100) NOT NULL UNIQUE,
    Description  NVARCHAR(250) NULL,
    UnitPrice    DECIMAL(12,2) NOT NULL CHECK (UnitPrice >= 0),
    Stock        INT           NOT NULL CHECK (Stock >= 0),
    ReorderLevel INT           NOT NULL CONSTRAINT DF_Parts_ReorderLevel DEFAULT 5 CHECK (ReorderLevel >= 0)
);
GO

-- 6. Parts used per Job
IF OBJECT_ID('dbo.JobParts', 'U') IS NULL
CREATE TABLE dbo.JobParts (
    JobPartID INT IDENTITY(1,1) PRIMARY KEY,
    JobID     INT           NOT NULL,
    PartID    INT           NOT NULL,
    Quantity  INT           NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(12,2) NOT NULL,
    CONSTRAINT FK_JobParts_Jobs  FOREIGN KEY (JobID)  REFERENCES dbo.Jobs(JobID),
    CONSTRAINT FK_JobParts_Parts FOREIGN KEY (PartID) REFERENCES dbo.Parts(PartID),
    CONSTRAINT UQ_JobParts UNIQUE (JobID, PartID)
);
GO

-- 7. Payments
IF OBJECT_ID('dbo.Payments', 'U') IS NULL
CREATE TABLE dbo.Payments (
    PaymentID            INT IDENTITY(1,1) PRIMARY KEY,
    JobID                INT           NOT NULL,
    Amount               DECIMAL(12,2) NOT NULL CHECK (Amount > 0),
    PaymentMethod        NVARCHAR(20)  NOT NULL,
    PaidAt               DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    TransactionReference NVARCHAR(100) NULL,
    CONSTRAINT FK_Payments_Jobs FOREIGN KEY (JobID) REFERENCES dbo.Jobs(JobID)
);
GO

-- 8. Job Status Audit Log
IF OBJECT_ID('dbo.JobStatusLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.JobStatusLog (
        LogID     INT IDENTITY(1,1) PRIMARY KEY,
        JobID     INT           NOT NULL,
        ChangedBy INT           NULL,
        Status    NVARCHAR(20)  NOT NULL,
        Note      NVARCHAR(300) NULL,
        ChangedAt DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
        FOREIGN KEY (JobID)     REFERENCES dbo.Jobs(JobID),
        FOREIGN KEY (ChangedBy) REFERENCES dbo.Users(UserID)
    );
END;
GO

-- 9. Spare Parts Stock Movement Audit Log
IF OBJECT_ID('dbo.StockMovements', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockMovements (
        MovementID     INT IDENTITY(1,1) PRIMARY KEY,
        PartID         INT           NOT NULL,
        ChangedBy      INT           NULL,
        QuantityChange INT           NOT NULL,
        Reason         NVARCHAR(250) NOT NULL,
        ChangedAt      DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
        FOREIGN KEY (PartID)    REFERENCES dbo.Parts(PartID),
        FOREIGN KEY (ChangedBy) REFERENCES dbo.Users(UserID)
    );
END;
GO

-- 10. Fixed Job Report View
CREATE OR ALTER VIEW dbo.vw_AutoCareJobReport
AS
SELECT
    j.JobID,
    j.CustomerID,
    u.FullName     AS CustomerName,
    u.Email        AS CustomerEmail,
    v.Registration AS RegistrationNumber,
    v.Brand        AS Make,
    v.Model,
    s.ServiceName,
    j.MechanicID,
    m.FullName     AS MechanicName,
    j.Status,
    j.RequestedAt  AS CreatedAt,
    j.AssignedAt,
    j.FinishedAt   AS CompletedAt,
    j.ServicePrice,
    j.TotalAmount
FROM dbo.Jobs j
LEFT JOIN dbo.Users    u ON j.CustomerID = u.UserID
LEFT JOIN dbo.Vehicles v ON j.VehicleID  = v.VehicleID
LEFT JOIN dbo.Services s ON j.ServiceID  = s.ServiceID
LEFT JOIN dbo.Users    m ON j.MechanicID = m.UserID;
GO

/* =====================================================================
   SAMPLE DATA (matches AutoCare Admin screenshots)
   Password for ALL sample accounts: AutoCare123
   ===================================================================== */

DECLARE @Hash NVARCHAR(500) = N'$2a$11$DaBJq6bBd11CaswoDPnEleT/0Ju9vpiGt94ReJHpqRMxwWIcrK/Nu';

-- Seed Users (IDs 1..10)
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    SET IDENTITY_INSERT dbo.Users ON;
    INSERT INTO dbo.Users (UserID, FullName, Email, Phone, Address, PasswordHash, Role, Specialization, Experience, Availability, IsActive, CreatedAt) VALUES
    (1,  'Administrator', 'admin@autocare.com',  '01700000000', 'Dhaka',                               @Hash, 'ADMIN',    NULL,                   NULL, 'AVAILABLE', 1, '2026-08-01'),
    (2,  'Rahim Khan',    'rahim@autocare.com',  '01811223344', 'Mirpur 10, Dhaka',                    @Hash, 'MECHANIC', 'Engine and Brakes',    '6',  'AVAILABLE', 1, '2026-08-05'),
    (3,  'Sadia Akter',   'sadia@autocare.com',  '01922334455', 'Uttara, Dhaka',                       @Hash, 'MECHANIC', 'Air Conditioning',     '4',  'BUSY',      1, '2026-08-07'),
    (4,  'Imran Ali',     'imran@autocare.com',  '01733445566', 'Banani, Dhaka',                       @Hash, 'MECHANIC', 'Tires and Suspension', '3',  'ON_LEAVE',  1, '2026-08-10'),
    (5,  'Faisal Haque',  'faisal@autocare.com', '01644556677', 'Mohammadpur, Dhaka',                  @Hash, 'MECHANIC', 'Electrical Systems',   '8',  'AVAILABLE', 0, '2026-08-12'),
    (6,  'Karim Uddin',   'karim@mail.com',      '01712345678', 'House 12, Road 5, Dhanmondi, Dhaka',  @Hash, 'CUSTOMER', NULL,                   NULL, 'AVAILABLE', 1, '2026-09-15'),
    (7,  'Nadia Rahman',  'nadia@mail.com',      '01855667788', 'Flat 4B, Sector 7, Uttara, Dhaka',    @Hash, 'CUSTOMER', NULL,                   NULL, 'AVAILABLE', 1, '2026-10-02'),
    (8,  'Tanvir Ahmed',  'tanvir@mail.com',     '01566778899', 'Agrabad C/A, Chattogram',             @Hash, 'CUSTOMER', NULL,                   NULL, 'AVAILABLE', 1, '2026-10-18'),
    (9,  'Imran Hossain', 'imran.h@mail.com',    '01977889900', 'Zindabazar, Sylhet',                  @Hash, 'CUSTOMER', NULL,                   NULL, 'AVAILABLE', 1, '2026-11-05'),
    (10, 'Farhana Islam', 'farhana@mail.com',    '01688990011', 'Sector 11, Mirpur, Dhaka',            @Hash, 'CUSTOMER', NULL,                   NULL, 'AVAILABLE', 0, '2026-08-20');
    SET IDENTITY_INSERT dbo.Users OFF;
END;
GO

-- Seed Vehicles (IDs 1..7)
IF NOT EXISTS (SELECT 1 FROM dbo.Vehicles)
BEGIN
    SET IDENTITY_INSERT dbo.Vehicles ON;
    INSERT INTO dbo.Vehicles (VehicleID, CustomerID, Registration, VehicleType, Brand, Model, VehicleYear) VALUES
    (1, 6,  'DHA-1234', 'CAR',        'Toyota', 'Axio',   2018),
    (2, 6,  'CTG-5678', 'CAR',        'Honda',  'Civic',  2020),
    (3, 6,  'DHA-9001', 'MOTORCYCLE', 'Yamaha', 'FZ',     2021),
    (4, 7,  'DHK-4521', 'CAR',        'Nissan', 'Sunny',  2017),
    (5, 8,  'DHA-3380', 'CAR',        'Honda',  'CR-V',   2019),
    (6, 9,  'CTG-7712', 'MOTORCYCLE', 'Suzuki', 'Gixxer', 2022),
    (7, 10, 'DHA-4410', 'CAR',        'Toyota', 'Premio', 2018);
    SET IDENTITY_INSERT dbo.Vehicles OFF;
END;
GO

-- Seed Services (IDs 1..7)
IF NOT EXISTS (SELECT 1 FROM dbo.Services)
BEGIN
    SET IDENTITY_INSERT dbo.Services ON;
    INSERT INTO dbo.Services (ServiceID, ServiceName, Description, EstimatedTime, Price, IsActive) VALUES
    (1, 'Oil Change',      'Engine oil and filter replacement',            '1',   1200, 1),
    (2, 'Brake Check',     'Brake pads and brake fluid inspection',        '1',    800, 1),
    (3, 'Engine Tune-up',  'Spark plugs, filters and engine diagnostics',  '3',   2500, 1),
    (4, 'AC Service',      'Cooling check, gas refill and filter cleaning','2',   1800, 1),
    (5, 'Tire Rotation',   'Rotate and balance all four tires',            '1',    600, 1),
    (6, 'Full Inspection', 'Complete 40-point vehicle inspection',         '2',   1500, 1),
    (7, 'Wheel Alignment', 'Computerized alignment of all wheels',         '1.5', 1400, 0);
    SET IDENTITY_INSERT dbo.Services OFF;
END;
GO

-- Seed Spare Parts (IDs 1..7)
IF NOT EXISTS (SELECT 1 FROM dbo.Parts)
BEGIN
    SET IDENTITY_INSERT dbo.Parts ON;
    INSERT INTO dbo.Parts (PartID, PartName, Description, UnitPrice, Stock, ReorderLevel) VALUES
    (1, 'Oil Filter',    'Standard spin-on oil filter',       300,  20, 5),
    (2, 'Brake Pad Set', 'Front brake pads, ceramic',         700,   8, 5),
    (3, 'Air Filter',    'Engine air filter element',         450,  12, 5),
    (4, 'Spark Plug Set','Set of four iridium spark plugs',   650,  15, 5),
    (5, 'AC Gas Refill', 'Refrigerant gas, one refill',       900,   6, 5),
    (6, 'Wiper Blade',   'Universal wiper blade, each',       350,   3, 5),
    (7, 'Battery 12V',   '12 volt car battery, 65Ah',        6500,   2, 3);
    SET IDENTITY_INSERT dbo.Parts OFF;
END;
GO

-- Seed Jobs (IDs 1..12)
IF NOT EXISTS (SELECT 1 FROM dbo.Jobs)
BEGIN
    SET IDENTITY_INSERT dbo.Jobs ON;
    INSERT INTO dbo.Jobs (JobID, CustomerID, VehicleID, ServiceID, MechanicID, ProblemDescription, Status, RequestedAt, AssignedAt, FinishedAt, ServicePrice, TotalAmount) VALUES
    (1,  6, 1, 1, 2,    'Oil light stays on', 'IN_PROGRESS', '2026-12-08', '2026-12-08', NULL,         1200, 1500),
    (2,  6, 2, 2, 2,    NULL,                 'COMPLETED',   '2026-12-01', '2026-12-01', '2026-12-02',  800, 1500),
    (3,  6, 3, 6, NULL, NULL,                 'PENDING',     '2026-12-10', NULL,         NULL,         1500, 1500),
    (4,  6, 1, 4, 3,    NULL,                 'PAID',        '2026-11-20', '2026-11-20', '2026-11-21', 1800, 1800),
    (5,  7, 4, 4, 2,    'AC blows warm air',  'ASSIGNED',    '2026-12-11', '2026-12-11', NULL,         1800, 1800),
    (6,  8, 5, 3, 2,    NULL,                 'PAID',        '2026-11-25', '2026-11-25', '2026-11-26', 2500, 2950),
    (7,  9, 6, 5, 2,    NULL,                 'PAID',        '2026-11-18', '2026-11-18', '2026-11-18',  600,  600),
    (8,  7, 4, 5, NULL, NULL,                 'PENDING',     '2026-12-12', NULL,         NULL,          600,  600),
    (9,  8, 5, 1, NULL, NULL,                 'PENDING',     '2026-12-13', NULL,         NULL,         1200, 1200),
    (10, 6, 1, 1, 2,    NULL,                 'PAID',        '2026-10-02', '2026-10-02', '2026-10-02', 1200, 1500),
    (11, 8, 5, 2, 3,    NULL,                 'PAID',        '2026-10-21', '2026-10-21', '2026-10-21',  800, 1500),
    (12, 9, 6, 6, 4,    NULL,                 'PAID',        '2026-09-09', '2026-09-09', '2026-09-09', 1500, 1500);
    SET IDENTITY_INSERT dbo.Jobs OFF;
END;
GO

-- Seed JobParts
IF NOT EXISTS (SELECT 1 FROM dbo.JobParts)
BEGIN
    INSERT INTO dbo.JobParts (JobID, PartID, Quantity, UnitPrice) VALUES
    (1, 1, 1, 300),
    (2, 2, 1, 700),
    (6, 3, 1, 450);
END;
GO

-- Seed Payments (Total revenue = 9,850 Tk)
IF NOT EXISTS (SELECT 1 FROM dbo.Payments)
BEGIN
    INSERT INTO dbo.Payments (JobID, Amount, PaymentMethod, PaidAt) VALUES
    (4,  1800, 'CASH',           '2026-11-22'),
    (6,  2950, 'CARD',           '2026-11-26'),
    (7,   600, 'CASH',           '2026-11-18'),
    (10, 1500, 'MOBILE_BANKING', '2026-10-03'),
    (11, 1500, 'CARD',           '2026-10-22'),
    (12, 1500, 'CASH',           '2026-09-10');
END;
GO

-- Quick verification output
SELECT 'Users'    AS TableName, COUNT(*) AS [RowCount] FROM dbo.Users
UNION ALL SELECT 'Vehicles', COUNT(*) FROM dbo.Vehicles
UNION ALL SELECT 'Services', COUNT(*) FROM dbo.Services
UNION ALL SELECT 'Parts',    COUNT(*) FROM dbo.Parts
UNION ALL SELECT 'Jobs',     COUNT(*) FROM dbo.Jobs
UNION ALL SELECT 'JobParts', COUNT(*) FROM dbo.JobParts
UNION ALL SELECT 'Payments', COUNT(*) FROM dbo.Payments;
GO

SELECT * FROM dbo.vw_AutoCareJobReport ORDER BY JobID;
GO

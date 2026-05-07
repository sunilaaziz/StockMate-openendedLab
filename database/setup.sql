-- ============================================================
-- StockMate Database Setup Script
-- Run this ONLY if NOT using EF Core migrations (Docker auto-migrates)
-- ============================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'StockMateDB')
BEGIN
    CREATE DATABASE StockMateDB;
END
GO

USE StockMateDB;
GO

-- ── Users Table ──────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Name        NVARCHAR(100)  NOT NULL,
        Username    NVARCHAR(50)   NOT NULL UNIQUE,
        Email       NVARCHAR(150)  NOT NULL,
        Phone       NVARCHAR(20)   NOT NULL DEFAULT '',
        PasswordHash NVARCHAR(256) NOT NULL,
        Role        INT            NOT NULL DEFAULT 1,  -- 0=Admin, 1=Staff
        IsActive    BIT            NOT NULL DEFAULT 1,
        CreatedAt   DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt   DATETIME2      NULL,
        Discriminator NVARCHAR(MAX) NOT NULL DEFAULT 'User'
    );
END
GO

-- ── Suppliers Table ──────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Suppliers')
BEGIN
    CREATE TABLE Suppliers (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Name        NVARCHAR(100) NOT NULL,
        Email       NVARCHAR(150) NOT NULL DEFAULT '',
        Phone       NVARCHAR(20)  NOT NULL DEFAULT '',
        CompanyName NVARCHAR(150) NOT NULL DEFAULT '',
        Address     NVARCHAR(300) NOT NULL DEFAULT '',
        IsActive    BIT           NOT NULL DEFAULT 1,
        CreatedAt   DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt   DATETIME2     NULL,
        Discriminator NVARCHAR(MAX) NOT NULL DEFAULT 'Supplier'
    );
END
GO

-- ── Products Table ───────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    CREATE TABLE Products (
        Id                INT IDENTITY(1,1) PRIMARY KEY,
        Name              NVARCHAR(150) NOT NULL,
        SKU               NVARCHAR(50)  NOT NULL UNIQUE,
        Category          NVARCHAR(100) NOT NULL DEFAULT '',
        Description       NVARCHAR(500) NOT NULL DEFAULT '',
        Price             DECIMAL(18,2) NOT NULL DEFAULT 0,
        StockQuantity     INT           NOT NULL DEFAULT 0,
        LowStockThreshold INT           NOT NULL DEFAULT 10,
        SupplierId        INT           NULL REFERENCES Suppliers(Id) ON DELETE SET NULL,
        IsActive          BIT           NOT NULL DEFAULT 1,
        CreatedAt         DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt         DATETIME2     NULL
    );
END
GO

-- ── StockTransactions Table ──────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StockTransactions')
BEGIN
    CREATE TABLE StockTransactions (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        ProductId       INT           NOT NULL REFERENCES Products(Id) ON DELETE CASCADE,
        UserId          INT           NOT NULL REFERENCES Users(Id),
        Type            INT           NOT NULL,  -- 0=StockIn, 1=StockOut, 2=Adjustment
        Quantity        INT           NOT NULL,
        Note            NVARCHAR(300) NOT NULL DEFAULT '',
        TransactionDate DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        CreatedAt       DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt       DATETIME2     NULL,
        TransactionKind NVARCHAR(MAX) NOT NULL DEFAULT 'Base'
    );
END
GO

-- ── Seed: Default Admin User ─────────────────────────────────────────────
-- Password: Admin@123 (BCrypt hashed)
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Name, Username, Email, Phone, PasswordHash, Role, IsActive, CreatedAt, Discriminator)
    VALUES (
        'Admin User',
        'admin',
        'admin@stockmate.com',
        '0300-0000000',
        '$2a$11$rBnqKZ5z5z5z5z5z5z5zuOQnFakeHashReplaceWithReal',
        0,
        1,
        '2025-01-01T00:00:00Z',
        'User'
    );
END
GO

-- ── Seed: Sample Suppliers ───────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM Suppliers WHERE CompanyName = 'TechParts Ltd')
BEGIN
    INSERT INTO Suppliers (Name, CompanyName, Email, Phone, Address, Discriminator)
    VALUES
    ('Ali Hassan',   'TechParts Ltd',    'ali@techparts.pk',    '0311-1111111', 'Lahore, Pakistan',    'Supplier'),
    ('Sara Khan',    'QuickSupply Co',   'sara@quicksupply.pk', '0322-2222222', 'Karachi, Pakistan',   'Supplier'),
    ('Bilal Ahmed',  'AlphaGoods',       'bilal@alphagoods.pk', '0333-3333333', 'Islamabad, Pakistan', 'Supplier');
END
GO

-- ── Seed: Sample Products ────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM Products WHERE SKU = 'ELEC-001')
BEGIN
    INSERT INTO Products (Name, SKU, Category, Description, Price, StockQuantity, LowStockThreshold, SupplierId)
    VALUES
    ('USB-C Cable 2m',     'ELEC-001', 'Electronics', 'Braided USB-C charging cable', 450.00,  50, 10, 1),
    ('Wireless Mouse',     'ELEC-002', 'Electronics', 'Ergonomic wireless mouse',     1200.00, 30, 5,  1),
    ('HDMI Cable 1.5m',    'ELEC-003', 'Electronics', '4K HDMI cable',               350.00,  8,  10, 1),
    ('A4 Paper Ream',      'STAT-001', 'Stationery',  '500 sheets A4 paper',         650.00,  100,20, 2),
    ('Blue Ballpoint Pen', 'STAT-002', 'Stationery',  'Box of 12 pens',              120.00,  5,  15, 2),
    ('Mechanical Keyboard','ELEC-004', 'Electronics', 'Tenkeyless mechanical KB',    4500.00, 15, 5,  1),
    ('Desk Lamp LED',      'FURN-001', 'Furniture',   'Adjustable LED desk lamp',    1800.00, 0,  5,  3),
    ('Office Chair',       'FURN-002', 'Furniture',   'Ergonomic mesh office chair', 18000.00,3,  2,  3);
END
GO

PRINT 'StockMate database setup complete.';
GO

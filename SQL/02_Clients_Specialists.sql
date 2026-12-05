-- TechSupportCoursework
-- Stored procedures for Clients and SupportSpecialists (full CRUD).
-- Run after creating the tables in TechSupportCoursework.
-- CREATE OR ALTER allows safe re-execution without deleting table data.

USE TechSupportCoursework;
GO

-- ============================================================
-- CLIENTS
-- ============================================================

-- Read: all clients
CREATE OR ALTER PROCEDURE dbo.GetAllClients
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ClientId, FullName, Email
    FROM dbo.Clients;
END;
GO

-- Read: one client
CREATE OR ALTER PROCEDURE dbo.GetClient
    @ClientId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ClientId, FullName, Email
    FROM dbo.Clients
    WHERE ClientId = @ClientId;
END;
GO

-- Create: return SQL Server-generated ClientId
CREATE OR ALTER PROCEDURE dbo.InsertClient
    @FullName NVARCHAR(100),
    @Email NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Clients (FullName, Email)
    OUTPUT INSERTED.ClientId
    VALUES (@FullName, @Email);
END;
GO

-- Update: keep the original ClientId
CREATE OR ALTER PROCEDURE dbo.UpdateClient
    @ClientId INT,
    @FullName NVARCHAR(100),
    @Email NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Clients
    SET FullName = @FullName,
        Email = @Email
    WHERE ClientId = @ClientId;
END;
GO

-- Delete: foreign keys prevent deletion of a client with requests
CREATE OR ALTER PROCEDURE dbo.DeleteClient
    @ClientId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Clients
    WHERE ClientId = @ClientId;
END;
GO

-- ============================================================
-- SUPPORT SPECIALISTS
-- ============================================================

-- Read: all specialists
CREATE OR ALTER PROCEDURE dbo.GetAllSpecialists
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SpecialistId, SpecialistName, SpecialistEmail
    FROM dbo.SupportSpecialists;
END;
GO

-- Read: one specialist
CREATE OR ALTER PROCEDURE dbo.GetSpecialist
    @SpecialistId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SpecialistId, SpecialistName, SpecialistEmail
    FROM dbo.SupportSpecialists
    WHERE SpecialistId = @SpecialistId;
END;
GO

-- Create: return SQL Server-generated SpecialistId
CREATE OR ALTER PROCEDURE dbo.InsertSpecialist
    @SpecialistName NVARCHAR(100),
    @SpecialistEmail NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.SupportSpecialists (SpecialistName, SpecialistEmail)
    OUTPUT INSERTED.SpecialistId
    VALUES (@SpecialistName, @SpecialistEmail);
END;
GO

-- Update: keep the original SpecialistId
CREATE OR ALTER PROCEDURE dbo.UpdateSpecialist
    @SpecialistId INT,
    @SpecialistName NVARCHAR(100),
    @SpecialistEmail NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.SupportSpecialists
    SET SpecialistName = @SpecialistName,
        SpecialistEmail = @SpecialistEmail
    WHERE SpecialistId = @SpecialistId;
END;
GO

-- Delete: foreign keys prevent deletion of a specialist with requests
CREATE OR ALTER PROCEDURE dbo.DeleteSpecialist
    @SpecialistId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.SupportSpecialists
    WHERE SpecialistId = @SpecialistId;
END;
GO

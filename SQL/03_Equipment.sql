
USE TechSupportCoursework;
GO

CREATE OR ALTER PROCEDURE dbo.GetAllEquipment
AS
BEGIN
    SET NOCOUNT ON;

    SELECT InventoryNumber, Name, Location
    FROM dbo.Equipment;
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetEquipment
    @InventoryNumber NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT InventoryNumber, Name, Location
    FROM dbo.Equipment
    WHERE InventoryNumber = @InventoryNumber;
END;
GO

CREATE OR ALTER PROCEDURE dbo.InsertEquipment
    @InventoryNumber NVARCHAR(50),
    @Name NVARCHAR(100),
    @Location NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Equipment
        (InventoryNumber, Name, Location)
    VALUES
        (@InventoryNumber, @Name, @Location);
END;
GO

CREATE OR ALTER PROCEDURE dbo.UpdateEquipment
    @InventoryNumber NVARCHAR(50),
    @Name NVARCHAR(100),
    @Location NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Equipment
    SET Name = @Name,
        Location = @Location
    WHERE InventoryNumber = @InventoryNumber;
END;
GO

CREATE OR ALTER PROCEDURE dbo.DeleteEquipment
    @InventoryNumber NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Equipment
    WHERE InventoryNumber = @InventoryNumber;
END;
GO


USE TechSupportCoursework;
GO

CREATE OR ALTER PROCEDURE dbo.GetAllRequests
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.*,
        c.FullName AS ClientFullName,
        c.Email AS ClientEmail,
        s.SpecialistName,
        s.SpecialistEmail,
        e.Name AS EquipmentName,
        e.Location AS EquipmentLocation,
        rr.WorkDescription,
        rr.ClosedAt
    FROM dbo.SupportRequests r
    INNER JOIN dbo.Clients c
        ON r.ClientId = c.ClientId
    LEFT JOIN dbo.SupportSpecialists s
        ON r.SpecialistId = s.SpecialistId
    LEFT JOIN dbo.Equipment e
        ON r.InventoryNumber = e.InventoryNumber
    LEFT JOIN dbo.RequestResults rr
        ON r.RequestNumber = rr.RequestNumber
    ORDER BY r.RequestNumber;
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetRequest
    @RequestNumber INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.*,
        c.FullName AS ClientFullName,
        c.Email AS ClientEmail,
        s.SpecialistName,
        s.SpecialistEmail,
        e.Name AS EquipmentName,
        e.Location AS EquipmentLocation,
        rr.WorkDescription,
        rr.ClosedAt
    FROM dbo.SupportRequests r
    INNER JOIN dbo.Clients c
        ON r.ClientId = c.ClientId
    LEFT JOIN dbo.SupportSpecialists s
        ON r.SpecialistId = s.SpecialistId
    LEFT JOIN dbo.Equipment e
        ON r.InventoryNumber = e.InventoryNumber
    LEFT JOIN dbo.RequestResults rr
        ON r.RequestNumber = rr.RequestNumber
    WHERE r.RequestNumber = @RequestNumber;
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetRequestsBySpecialist
    @SpecialistId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.*,
        c.FullName AS ClientFullName,
        c.Email AS ClientEmail,
        s.SpecialistName,
        s.SpecialistEmail,
        e.Name AS EquipmentName,
        e.Location AS EquipmentLocation,
        rr.WorkDescription,
        rr.ClosedAt
    FROM dbo.SupportRequests r
    INNER JOIN dbo.Clients c
        ON r.ClientId = c.ClientId
    LEFT JOIN dbo.SupportSpecialists s
        ON r.SpecialistId = s.SpecialistId
    LEFT JOIN dbo.Equipment e
        ON r.InventoryNumber = e.InventoryNumber
    LEFT JOIN dbo.RequestResults rr
        ON r.RequestNumber = rr.RequestNumber
    WHERE r.SpecialistId = @SpecialistId
    ORDER BY r.RequestNumber;
END;
GO

CREATE OR ALTER PROCEDURE dbo.InsertRequest
    @ClientId INT,
    @Description NVARCHAR(1000),
    @Priority NVARCHAR(20),
    @DateOfCreate DATETIME2,
    @RequestType NVARCHAR(20),
    @InventoryNumber NVARCHAR(50) = NULL,
    @SoftwareName NVARCHAR(150) = NULL,
    @SoftwareAction NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.SupportRequests
    (
        ClientId,
        Description,
        Priority,
        Status,
        DateOfCreate,
        RequestType,
        InventoryNumber,
        SoftwareName,
        SoftwareAction
    )
    OUTPUT INSERTED.RequestNumber
    VALUES
    (
        @ClientId,
        @Description,
        @Priority,
        N'New',
        @DateOfCreate,
        @RequestType,
        @InventoryNumber,
        @SoftwareName,
        @SoftwareAction
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.UpdateRequest
    @RequestNumber INT,
    @Description NVARCHAR(1000),
    @Priority NVARCHAR(20),
    @Status NVARCHAR(20),
    @SpecialistId INT = NULL,
    @WorkDescription NVARCHAR(1000) = NULL,
    @ClosedAt DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.SupportRequests
        SET Description = @Description,
            Priority = @Priority,
            Status = @Status,
            SpecialistId = @SpecialistId
        WHERE RequestNumber = @RequestNumber;

        IF @@ROWCOUNT = 0
            THROW 50001, N'Заявка не найдена', 1;

        IF @Status = N'Closed'
        BEGIN
            IF NULLIF(LTRIM(RTRIM(@WorkDescription)), N'') IS NULL
                OR @ClosedAt IS NULL
                THROW 50002, N'Не указан результат закрытия заявки', 1;

            IF EXISTS (
                SELECT 1
                FROM dbo.RequestResults
                WHERE RequestNumber = @RequestNumber
            )
            BEGIN
                UPDATE dbo.RequestResults
                SET WorkDescription = @WorkDescription,
                    ClosedAt = @ClosedAt
                WHERE RequestNumber = @RequestNumber;
            END
            ELSE
            BEGIN
                INSERT INTO dbo.RequestResults
                    (RequestNumber, WorkDescription, ClosedAt)
                VALUES
                    (@RequestNumber, @WorkDescription, @ClosedAt);
            END
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.DeleteRequest
    @RequestNumber INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.SupportRequests
    WHERE RequestNumber = @RequestNumber;
END;
GO

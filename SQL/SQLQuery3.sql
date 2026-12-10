
CREATE OR ALTER PROCEDURE dbo.GetRequestsByClient
    @ClientId INT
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
    INNER JOIN dbo.Clients c ON r.ClientId = c.ClientId
    LEFT JOIN dbo.SupportSpecialists s ON r.SpecialistId = s.SpecialistId
    LEFT JOIN dbo.Equipment e ON r.InventoryNumber = e.InventoryNumber
    LEFT JOIN dbo.RequestResults rr ON r.RequestNumber = rr.RequestNumber
    WHERE r.ClientId = @ClientId
    ORDER BY r.RequestNumber;
END;
GO

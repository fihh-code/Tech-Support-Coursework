USE TechSupportCoursework;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM dbo.Clients WHERE Email = N'demo.smirnova@example.com')
        INSERT INTO dbo.Clients (FullName, Email)
        VALUES (N'Смирнова Анна Олеговна', N'demo.smirnova@example.com');

    IF NOT EXISTS (SELECT 1 FROM dbo.Clients WHERE Email = N'demo.ivanov@example.com')
        INSERT INTO dbo.Clients (FullName, Email)
        VALUES (N'Иванов Алексей Сергеевич', N'demo.ivanov@example.com');

    IF NOT EXISTS (SELECT 1 FROM dbo.SupportSpecialists WHERE SpecialistEmail = N'demo.petrov@example.com')
        INSERT INTO dbo.SupportSpecialists (SpecialistName, SpecialistEmail)
        VALUES (N'Петров Дмитрий Андреевич', N'demo.petrov@example.com');

    IF NOT EXISTS (SELECT 1 FROM dbo.Equipment WHERE InventoryNumber = N'DEMO-001')
        INSERT INTO dbo.Equipment (InventoryNumber, Name, Location)
        VALUES (N'DEMO-001', N'Принтер', N'Кабинет 305');

    IF NOT EXISTS (SELECT 1 FROM dbo.Equipment WHERE InventoryNumber = N'DEMO-002')
        INSERT INTO dbo.Equipment (InventoryNumber, Name, Location)
        VALUES (N'DEMO-002', N'Монитор', N'Кабинет 307');

    DECLARE @Anna INT = (SELECT TOP (1) ClientId FROM dbo.Clients WHERE Email = N'demo.smirnova@example.com' ORDER BY ClientId);
    DECLARE @Alexey INT = (SELECT TOP (1) ClientId FROM dbo.Clients WHERE Email = N'demo.ivanov@example.com' ORDER BY ClientId);
    DECLARE @Specialist INT = (SELECT TOP (1) SpecialistId FROM dbo.SupportSpecialists WHERE SpecialistEmail = N'demo.petrov@example.com' ORDER BY SpecialistId);
    DECLARE @AnnaName NVARCHAR(100) = (SELECT FullName FROM dbo.Clients WHERE ClientId = @Anna);
    DECLARE @SpecialistName NVARCHAR(100) = (SELECT SpecialistName FROM dbo.SupportSpecialists WHERE SpecialistId = @Specialist);
    DECLARE @Now DATETIME2 = SYSDATETIME();
    DECLARE @RequestNumber INT;

    IF NOT EXISTS (SELECT 1 FROM dbo.SupportRequests WHERE ClientId = @Anna AND Description = N'Принтер не печатает документы.')
        INSERT INTO dbo.SupportRequests (ClientId, SpecialistId, Description, Priority, Status, DateOfCreate, RequestType, InventoryNumber, SoftwareName, SoftwareAction)
        VALUES (@Anna, NULL, N'Принтер не печатает документы.', N'High', N'New', DATEADD(MINUTE, -30, @Now), N'Equipment', N'DEMO-001', NULL, NULL);

    IF NOT EXISTS (SELECT 1 FROM dbo.SupportRequests WHERE ClientId = @Alexey AND Description = N'Необходимо установить Google Chrome.')
        INSERT INTO dbo.SupportRequests (ClientId, SpecialistId, Description, Priority, Status, DateOfCreate, RequestType, InventoryNumber, SoftwareName, SoftwareAction)
        VALUES (@Alexey, NULL, N'Необходимо установить Google Chrome.', N'Low', N'New', DATEADD(MINUTE, -15, @Now), N'Software', NULL, N'Google Chrome', N'Installation');

    IF NOT EXISTS (SELECT 1 FROM dbo.SupportRequests WHERE ClientId = @Anna AND Description = N'Microsoft Word не открывает документы.')
    BEGIN
        INSERT INTO dbo.SupportRequests (ClientId, SpecialistId, Description, Priority, Status, DateOfCreate, RequestType, InventoryNumber, SoftwareName, SoftwareAction)
        VALUES (@Anna, @Specialist, N'Microsoft Word не открывает документы.', N'Medium', N'InProgress', DATEADD(HOUR, -2, @Now), N'Software', NULL, N'Microsoft Word', N'Troubleshooting');

        SET @RequestNumber = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.RequestMessages (RequestNumber, SenderName, SenderRole, MessageText, SentAt)
        VALUES
        (@RequestNumber, @SpecialistName, N'Specialist', N'Уточните, появляется ли сообщение об ошибке при открытии файла?', DATEADD(MINUTE, -90, @Now)),
        (@RequestNumber, @AnnaName, N'Client', N'Да, программа сообщает, что не удалось открыть документ.', DATEADD(MINUTE, -80, @Now));
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.SupportRequests WHERE ClientId = @Anna AND Description = N'На мониторе отсутствует изображение.')
    BEGIN
        INSERT INTO dbo.SupportRequests (ClientId, SpecialistId, Description, Priority, Status, DateOfCreate, RequestType, InventoryNumber, SoftwareName, SoftwareAction)
        VALUES (@Anna, @Specialist, N'На мониторе отсутствует изображение.', N'High', N'Closed', DATEADD(DAY, -1, @Now), N'Equipment', N'DEMO-002', NULL, NULL);

        SET @RequestNumber = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.RequestResults (RequestNumber, WorkDescription, ClosedAt)
        VALUES (@RequestNumber, N'Заменён кабель HDMI. Изображение восстановлено, работоспособность проверена.', DATEADD(HOUR, -20, @Now));
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT ClientId AS ID, FullName AS [ФИО клиента]
FROM dbo.Clients
WHERE Email IN (N'demo.smirnova@example.com', N'demo.ivanov@example.com');

SELECT SpecialistId AS ID, SpecialistName AS [ФИО специалиста]
FROM dbo.SupportSpecialists
WHERE SpecialistEmail = N'demo.petrov@example.com';
GO

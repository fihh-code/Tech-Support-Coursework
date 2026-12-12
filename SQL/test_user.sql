
USE TechSupportCoursework;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Clients WHERE ClientId = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Clients ON;

    INSERT INTO dbo.Clients (ClientId, FullName, Email)
    VALUES (1, N'Имя', N'client@test.ru');

    SET IDENTITY_INSERT dbo.Clients OFF;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.SupportSpecialists WHERE SpecialistId = 1)
BEGIN
    SET IDENTITY_INSERT dbo.SupportSpecialists ON;

    INSERT INTO dbo.SupportSpecialists (SpecialistId, SpecialistName, SpecialistEmail)
    VALUES (1, N'Имя', N'specialist@test.ru');

    SET IDENTITY_INSERT dbo.SupportSpecialists OFF;
END;

SELECT * FROM dbo.Clients;
SELECT * FROM dbo.SupportSpecialists;

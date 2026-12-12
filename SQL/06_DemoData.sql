-- Optional: only fills empty reference tables. Does not remove or alter existing data.
USE TechSupportCoursework;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Clients)
    INSERT INTO dbo.Clients (FullName, Email)
    VALUES (N'Иванов Иван Иванович', N'ivanov@example.com');
IF NOT EXISTS (SELECT 1 FROM dbo.SupportSpecialists)
    INSERT INTO dbo.SupportSpecialists (SpecialistName, SpecialistEmail)
    VALUES (N'Петров Пётр Петрович', N'petrov@example.com');
IF NOT EXISTS (SELECT 1 FROM dbo.Equipment)
    INSERT INTO dbo.Equipment (InventoryNumber, Name, Location)
    VALUES (N'001', N'Принтер', N'Кабинет 305');
GO
SELECT ClientId, FullName FROM dbo.Clients;
SELECT SpecialistId, SpecialistName FROM dbo.SupportSpecialists;
SELECT InventoryNumber, Name, Location FROM dbo.Equipment;

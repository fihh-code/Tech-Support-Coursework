
USE TechSupportCoursework;
GO

IF OBJECT_ID(N'dbo.RequestMessages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RequestMessages
    (
        MessageId INT IDENTITY(1,1) PRIMARY KEY,
        RequestNumber INT NOT NULL,
        SenderName NVARCHAR(100) NOT NULL,
        SenderRole NVARCHAR(20) NOT NULL,
        MessageText NVARCHAR(1000) NOT NULL,
        SentAt DATETIME2 NOT NULL,

        CONSTRAINT FK_RequestMessages_SupportRequests
            FOREIGN KEY (RequestNumber) REFERENCES dbo.SupportRequests(RequestNumber) ON DELETE CASCADE,
        CONSTRAINT CK_RequestMessages_SenderRole
            CHECK (SenderRole IN (N'Client', N'Specialist')),
        CONSTRAINT CK_RequestMessages_MessageText
            CHECK (LEN(LTRIM(RTRIM(MessageText))) > 0)
    );

    CREATE INDEX IX_RequestMessages_RequestNumber_SentAt
        ON dbo.RequestMessages(RequestNumber, SentAt, MessageId);
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetMessagesByRequest
    @RequestNumber INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MessageId, RequestNumber, SenderName, SenderRole, MessageText, SentAt
    FROM dbo.RequestMessages
    WHERE RequestNumber = @RequestNumber
    ORDER BY SentAt, MessageId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.InsertMessage
    @RequestNumber INT,
    @SenderName NVARCHAR(100),
    @SenderRole NVARCHAR(20),
    @MessageText NVARCHAR(1000),
    @SentAt DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.SupportRequests
        WHERE RequestNumber = @RequestNumber AND Status = N'InProgress'
    )
        THROW 50010, N'Заявка не найдена или переписка по ней недоступна', 1;

    INSERT INTO dbo.RequestMessages (RequestNumber, SenderName, SenderRole, MessageText, SentAt)
    OUTPUT INSERTED.MessageId
    VALUES (@RequestNumber, @SenderName, @SenderRole, @MessageText, @SentAt);
END;
GO

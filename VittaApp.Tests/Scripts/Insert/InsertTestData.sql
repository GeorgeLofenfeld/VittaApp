-- Вставка тестовых данных в таблицу dbo.Orders
DECLARE @i INT = 1;

WHILE @i <= 100
BEGIN
    DECLARE @Date DATETIME = DATEADD(DAY, -ABS(CHECKSUM(NEWID())) % 365, GETDATE());
    DECLARE @Sum DECIMAL(18, 2) = CAST((ABS(CHECKSUM(NEWID())) % 99000 + 1000) / 100.0 AS DECIMAL(18, 2));

    INSERT INTO [dbo].[Orders] ([Date], [Sum], [PaymentSum])
    VALUES (@Date, @Sum, 0.00);

    SET @i = @i + 1;
END
GO

-- Вставка тестовых данных в таблицу dbo.ArrivalMoney
DECLARE @i INT = 1;

WHILE @i <= 100
BEGIN
    DECLARE @Date DATETIME = DATEADD(DAY, -ABS(CHECKSUM(NEWID())) % 365, GETDATE());
    DECLARE @Sum DECIMAL(18, 2) = CAST((ABS(CHECKSUM(NEWID())) % 99000 + 1000) / 100.0 AS DECIMAL(18, 2));

    INSERT INTO [dbo].[ArrivalMoney] ([Date], [Sum], [Rest])
    VALUES (@Date, @Sum, @Sum);

    SET @i = @i + 1;
END
GO
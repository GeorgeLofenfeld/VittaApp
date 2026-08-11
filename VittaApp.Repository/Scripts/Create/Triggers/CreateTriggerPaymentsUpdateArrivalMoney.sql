-- Триггер для обновления dbo.ArrivalMoney.Rest
IF OBJECT_ID(N'[dbo].[TR_PaymentUpdateArrivalMoney]', N'TR') IS NOT NULL
DROP TRIGGER [dbo].[TR_PaymentUpdateArrivalMoney];
GO

CREATE TRIGGER [dbo].[TR_PaymentUpdateArrivalMoney]
ON [dbo].[Payments]
AFTER INSERT
AS
BEGIN
SET NOCOUNT ON;

WITH AffectedCash AS (SELECT [ArrivalMoney] FROM inserted)
UPDATE pd
SET pd.[Rest] = pd.[Sum] - ISNULL(p.[TotalSpent], 0)
FROM [dbo].[ArrivalMoney] pd
INNER JOIN AffectedCash ac ON pd.[Number] = ac.[ArrivalMoney]
LEFT JOIN (
SELECT [ArrivalMoney], SUM([PaymentSum]) AS [TotalSpent]
FROM [dbo].[Payments]
GROUP BY [ArrivalMoney]
) p ON pd.[Number] = p.[ArrivalMoney];
END;
GO
-- Триггер для обновления dbo.Orders.PaymentSum
IF OBJECT_ID(N'[dbo].[TR_PaymentsUpdateOrders]', N'TR') IS NOT NULL
DROP TRIGGER [dbo].[TR_PaymentsUpdateOrders];
GO

CREATE TRIGGER [dbo].[TR_PaymentsUpdateOrders] 
ON [dbo].[Payments] 
AFTER INSERT
AS 
BEGIN
SET NOCOUNT ON;

WITH AffectedOrders AS (SELECT [Order] FROM inserted)
UPDATE z
SET z.[PaymentSum] = ISNULL(p.[TotalPaid], 0)
FROM [dbo].[Orders] z
INNER JOIN AffectedOrders ao ON z.[Number] = ao.[Order]
LEFT JOIN (
SELECT [Order], SUM([PaymentSum]) AS [TotalPaid]
FROM [dbo].[Payments]
GROUP BY [Order]
) p ON z.[Number] = p.[Order];
END;
GO
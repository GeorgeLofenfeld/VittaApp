-- Индекс dbo.Payments.ArrivalMoney
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Payments]') AND name = N'IX_PaymentsArrivalMoney')
BEGIN
CREATE NONCLUSTERED INDEX [IX_PaymentsArrivalMoney] ON [dbo].[Payments] ([ArrivalMoney] ASC);
END
GO
-- Индекс dbo.Payments.Order
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Payments]') AND name = N'IX_PaymentsOrder')
BEGIN
CREATE NONCLUSTERED INDEX [IX_PaymentsOrder] ON [dbo].[Payments] ([Order] ASC);
END
GO
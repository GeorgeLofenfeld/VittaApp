-- Внешний ключ dbo.Payments.ArrivalMoney -> dbo.ArrivalMoney.Number
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_PaymentsToArrivalMoney]') AND parent_object_id = OBJECT_ID(N'[dbo].[Payments]'))
BEGIN
ALTER TABLE [dbo].[Payments] WITH CHECK
ADD CONSTRAINT [FK_PaymentsToArrivalMoney] FOREIGN KEY([ArrivalMoney])
REFERENCES [dbo].[ArrivalMoney] ([Number])
ON DELETE CASCADE;

ALTER TABLE [dbo].[Payments] CHECK CONSTRAINT [FK_ArrivalMoney];
END
GO
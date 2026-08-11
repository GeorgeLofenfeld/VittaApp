-- Внешний ключ dbo.Payments.Order -> dbo.Orders.Number
IF NOT EXISTS 
(SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_PaymentsToOrders]') AND parent_object_id = OBJECT_ID(N'[dbo].[Payments]'))
BEGIN
ALTER TABLE [dbo].[Payments] WITH CHECK 
ADD CONSTRAINT [FK_PaymentsToOrders] FOREIGN KEY([Order])
REFERENCES [dbo].[Orders] ([Number]) 
ON DELETE CASCADE;

ALTER TABLE [dbo].[Payments] CHECK CONSTRAINT [FK_PaymentsToOrders];
END
GO
-- Создание таблицы dbo.Orders
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Orders]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Orders] (
        [Number] INT IDENTITY(1,1) NOT NULL,
        [Date] DATETIME NOT NULL,
        [Sum] DECIMAL(18, 2) NOT NULL,
        [PaymentSum] DECIMAL(18, 2) NOT NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY CLUSTERED ([Number] ASC),
        CONSTRAINT [CK_Orders_PaymentSum_LE_Sum] CHECK ([PaymentSum] <= [Sum])
    );
END
GO

-- Комментарий к таблице "Orders"
IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[Orders]') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Информация о заказах' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Информация о заказах' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders';

-- Комментарии к полям таблицы "Orders"
IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[Orders]') AND minor_id = COLUMNPROPERTY(OBJECT_ID(N'[dbo].[Orders]'), N'Number', 'ColumnID') AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Уникальный номер заказа (Первичный ключ)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'Number';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Уникальный номер заказа (Первичный ключ)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'Number';

IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[Orders]') AND minor_id = COLUMNPROPERTY(OBJECT_ID(N'[dbo].[Orders]'), N'Date', 'ColumnID') AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Дата и время оформления заказа' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'Date';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Дата и время оформления заказа' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'Date';

IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[Orders]') AND minor_id = COLUMNPROPERTY(OBJECT_ID(N'[dbo].[Orders]'), N'Sum', 'ColumnID') AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Общая сумма заказа' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'Sum';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Общая сумма заказа' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'Sum';

IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[Orders]') AND minor_id = COLUMNPROPERTY(OBJECT_ID(N'[dbo].[Orders]'), N'PaymentSum', 'ColumnID') AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Фактически оплаченная сумма по заказу (расчетное поле)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'PaymentSum';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Фактически оплаченная сумма по заказу (расчетное поле)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Orders', @level2type=N'COLUMN',@level2name=N'PaymentSum';
GO
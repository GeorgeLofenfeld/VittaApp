-- Создание таблицы dbo.Payments
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Payments]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Payments] (
        [ID] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        [Order] INT NOT NULL,
        [ArrivalMoney] INT NOT NULL,
        [PaymentSum] DECIMAL(18, 2) NOT NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY CLUSTERED ([ID] ASC)
    );
END
GO

-- Комментарий к таблице dbo.Payments
IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[Payments]') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Связующая таблица распределения денег по заказам' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Payments';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Связующая таблица распределения денег по заказам' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Payments';

 -- Комментарии к полям таблицы dbo.Payments
IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[Payments]') AND minor_id = COLUMNPROPERTY(OBJECT_ID(N'[dbo].[Payments]'), N'ID', 'ColumnID') AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Уникальный идентификатор строки связи (GUID)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Payments', @level2type=N'COLUMN',@level2name=N'ID';
ELSE 
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Уникальный идентификатор строки связи (GUID)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Payments', @level2type=N'COLUMN',@level2name=N'ID';

IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[Payments]') AND minor_id = COLUMNPROPERTY(OBJECT_ID(N'[dbo].[Payments]'), N'Order', 'ColumnID') AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ссылка на таблицу dbo.Orders (Внешний ключ)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Payments', @level2type=N'COLUMN',@level2name=N'Order';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ссылка на таблицу dbo.Orders (Внешний ключ)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Payments', @level2type=N'COLUMN',@level2name=N'Order';

IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[Payments]') AND minor_id = COLUMNPROPERTY(OBJECT_ID(N'[dbo].[Payments]'), N'ArrivalMoney', 'ColumnID') AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Ссылка на таблицу dbo.ArrivalMoney (Внешний ключ)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Payments', @level2type=N'COLUMN',@level2name=N'ArrivalMoney';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Ссылка на таблицу dbo.ArrivalMoney (Внешний ключ)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Payments', @level2type=N'COLUMN',@level2name=N'ArrivalMoney';

IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[Payments]') AND minor_id = COLUMNPROPERTY(OBJECT_ID(N'[dbo].[Payments]'), N'PaymentSum', 'ColumnID') AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Размер суммы из данного прихода, направленный на этот заказ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Payments', @level2type=N'COLUMN',@level2name=N'PaymentSum';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Размер суммы из данного прихода, направленный на этот заказ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Payments', @level2type=N'COLUMN',@level2name=N'PaymentSum';
GO
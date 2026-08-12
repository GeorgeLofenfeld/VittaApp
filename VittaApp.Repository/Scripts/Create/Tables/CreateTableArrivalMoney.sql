-- Создание таблицы dbo.ArrivalMoney
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ArrivalMoney]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ArrivalMoney] (
        [Number] INT IDENTITY(1,1) NOT NULL,
        [Date] DATETIME NOT NULL,
        [Sum] DECIMAL(18, 2) NOT NULL,
        [Rest] DECIMAL(18, 2) NOT NULL,
        CONSTRAINT [PK_ArrivalMoney] PRIMARY KEY CLUSTERED ([Number] ASC),
        CONSTRAINT [CK_ArrivalMoney_Rest_NonNegative] CHECK ([Rest] >= 0)
    );
END
GO

-- Комментарий к таблице ArrivalMoney
IF NOT EXISTS (SELECT * FROM sys.extended_properties WHERE major_id = OBJECT_ID(N'[dbo].[ArrivalMoney]') AND minor_id = 0 AND name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Документы поступления денежных средств' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ArrivalMoney';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Документы поступления денежных средств' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ArrivalMoney';

-- Комментарии к полям таблицы ArrivalMoney
IF NOT EXISTS (SELECT ep.* FROM sys.extended_properties ep INNER JOIN sys.columns c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id WHERE c.object_id = OBJECT_ID(N'[dbo].[ArrivalMoney]') AND c.name = N'Number' AND ep.name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Уникальный номер платежного поручения/чека' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ArrivalMoney', @level2type=N'COLUMN',@level2name=N'Number';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Уникальный номер платежного поручения/чека' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ArrivalMoney', @level2type=N'COLUMN',@level2name=N'Number';

IF NOT EXISTS (SELECT ep.* FROM sys.extended_properties ep INNER JOIN sys.columns c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id WHERE c.object_id = OBJECT_ID(N'[dbo].[ArrivalMoney]') AND c.name = N'Date' AND ep.name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Дата поступления денег' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ArrivalMoney', @level2type=N'COLUMN',@level2name=N'Date';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Дата поступления денег' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ArrivalMoney', @level2type=N'COLUMN',@level2name=N'Date';

IF NOT EXISTS (SELECT ep.* FROM sys.extended_properties ep INNER JOIN sys.columns c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id WHERE c.object_id = OBJECT_ID(N'[dbo].[ArrivalMoney]') AND c.name = N'Sum' AND ep.name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Общая сумма поступивших денег' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ArrivalMoney', @level2type=N'COLUMN',@level2name=N'Sum';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Общая сумма поступивших денег' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ArrivalMoney', @level2type=N'COLUMN',@level2name=N'Sum';

IF NOT EXISTS (SELECT ep.* FROM sys.extended_properties ep INNER JOIN sys.columns c ON ep.major_id = c.object_id AND ep.minor_id = c.column_id WHERE c.object_id = OBJECT_ID(N'[dbo].[ArrivalMoney]') AND c.name = N'Rest' AND ep.name = N'MS_Description')
    EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Нераспределенный остаток денег (расчетное поле)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ArrivalMoney', @level2type=N'COLUMN',@level2name=N'Rest';
ELSE
    EXEC sys.sp_updateextendedproperty @name=N'MS_Description', @value=N'Нераспределенный остаток денег (расчетное поле)' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'ArrivalMoney', @level2type=N'COLUMN',@level2name=N'Rest';
GO
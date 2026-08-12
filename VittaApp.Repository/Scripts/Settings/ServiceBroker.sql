-- Переключаемся на системную базу master
USE master;
GO

-- Включаем Service Broker
ALTER DATABASE Vitta SET ENABLE_BROKER WITH ROLLBACK IMMEDIATE;
GO

-- Проверяем статус
SELECT name, is_broker_enabled FROM sys.databases WHERE name = 'Vitta';
GO

-- (!) Опционально: даем права доменному пользователю (или группе) на работу с уведомлениями
USE Vitta;
GO

GRANT SUBSCRIBE QUERY NOTIFICATIONS TO [DOMAIN\Имя_Пользователя_Или_Группы];
GRANT CREATE QUEUE TO [DOMAIN\Имя_Пользователя_Или_Группы];
GRANT CREATE SERVICE TO [DOMAIN\Имя_Пользователя_Или_Группы];
GRANT VIEW DEFINITION TO [DOMAIN\Имя_Пользователя_Или_Группы];
GO
USE master;
GO
IF NOT EXISTS (
    SELECT name 
    FROM sys.databases 
    WHERE name = N'Vitta'
)
BEGIN
    CREATE DATABASE Vitta;
END
GO
CREATE DATABASE ShopDb;
GO

USE ShopDb;
GO

CREATE TABLE dbo.Products (
        Id    INT           NOT NULL PRIMARY KEY,
        Name  NVARCHAR(100) NOT NULL,
        Price DECIMAL(18,2) NOT NULL
    );
GO

INSERT INTO dbo.Products (Id, Name, Price)
    VALUES
        (1, 'Keyboard', 49.99),
        (2, 'Mouse',    19.50),
        (3, 'Monitor', 179.00);


GO
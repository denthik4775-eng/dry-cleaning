-- =====================================================================
-- Курсовой проект. Информационная система «Химчистка»
-- База данных DryCleaningDB для Microsoft SQL Server 2022
-- Студент: Кузьмин Данила Дмитриевич, группа 424
-- Скрипт пересоздаёт учебную базу данных со структурой и данными.
-- =====================================================================

IF DB_ID(N'DryCleaningDB') IS NOT NULL
BEGIN
    ALTER DATABASE DryCleaningDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE DryCleaningDB;
END;
GO

CREATE DATABASE DryCleaningDB;
GO

USE DryCleaningDB;
GO

-- ---------------------------------------------------------------------
-- 1. Справочники и таблицы предметной области
-- ---------------------------------------------------------------------

CREATE TABLE dbo.Branches (
    BranchId    INT            IDENTITY(1,1) NOT NULL,
    Name        NVARCHAR(100)  NOT NULL,
    Address     NVARCHAR(200)  NULL,
    Phone       NVARCHAR(20)   NULL,
    CONSTRAINT PK_Branches PRIMARY KEY (BranchId),
    CONSTRAINT UQ_Branches_Name UNIQUE (Name),
    CONSTRAINT CK_Branches_Name CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);
GO

CREATE TABLE dbo.Clients (
    ClientId    INT            IDENTITY(1,1) NOT NULL,
    LastName    NVARCHAR(50)   NOT NULL,
    FirstName   NVARCHAR(50)   NOT NULL,
    MiddleName  NVARCHAR(50)   NULL,
    Phone       NVARCHAR(20)   NULL,
    IsRegular   BIT            NOT NULL CONSTRAINT DF_Clients_IsRegular DEFAULT (0),
    CreatedAt   DATETIME2(0)   NOT NULL CONSTRAINT DF_Clients_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Clients PRIMARY KEY (ClientId),
    CONSTRAINT CK_Clients_LastName CHECK (LEN(LTRIM(RTRIM(LastName))) > 0),
    CONSTRAINT CK_Clients_FirstName CHECK (LEN(LTRIM(RTRIM(FirstName))) > 0)
);
GO

CREATE TABLE dbo.ServiceTypes (
    ServiceTypeId INT            IDENTITY(1,1) NOT NULL,
    Name          NVARCHAR(100)  NOT NULL,
    ServiceKind   NVARCHAR(50)   NOT NULL,
    BasePrice     DECIMAL(10,2)  NOT NULL,
    CONSTRAINT PK_ServiceTypes PRIMARY KEY (ServiceTypeId),
    CONSTRAINT UQ_ServiceTypes_Name UNIQUE (Name),
    CONSTRAINT CK_ServiceTypes_BasePrice CHECK (BasePrice >= 0),
    CONSTRAINT CK_ServiceTypes_ServiceKind CHECK (LEN(LTRIM(RTRIM(ServiceKind))) > 0)
);
GO

CREATE TABLE dbo.ComplexityRates (
    ComplexityRateId TINYINT        NOT NULL,
    Name             NVARCHAR(30)   NOT NULL,
    RatePercent      DECIMAL(5,2)   NOT NULL,
    CONSTRAINT PK_ComplexityRates PRIMARY KEY (ComplexityRateId),
    CONSTRAINT UQ_ComplexityRates_Name UNIQUE (Name),
    CONSTRAINT CK_ComplexityRates_Percent CHECK (RatePercent BETWEEN 0 AND 100)
);
GO

CREATE TABLE dbo.UrgencyRates (
    UrgencyRateId    TINYINT        NOT NULL,
    Name             NVARCHAR(30)   NOT NULL,
    RatePercent      DECIMAL(5,2)   NOT NULL,
    CONSTRAINT PK_UrgencyRates PRIMARY KEY (UrgencyRateId),
    CONSTRAINT UQ_UrgencyRates_Name UNIQUE (Name),
    CONSTRAINT CK_UrgencyRates_Percent CHECK (RatePercent BETWEEN 0 AND 100)
);
GO

CREATE TABLE dbo.Users (
    UserId       INT            IDENTITY(1,1) NOT NULL,
    Login        NVARCHAR(50)   NOT NULL,
    PasswordHash NVARCHAR(64)   NOT NULL,
    Role         NVARCHAR(20)   NOT NULL,
    FullName     NVARCHAR(100)  NOT NULL,
    BranchId     INT            NULL,
    IsActive     BIT            NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Login UNIQUE (Login),
    CONSTRAINT CK_Users_Role CHECK (Role IN (N'Администратор', N'Менеджер', N'Приёмщик')),
    CONSTRAINT FK_Users_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (BranchId),
    CONSTRAINT CK_Users_Branch CHECK (Role <> N'Приёмщик' OR BranchId IS NOT NULL)
);
GO

CREATE TABLE dbo.Orders (
    OrderId           INT            IDENTITY(1,1) NOT NULL,
    ClientId          INT            NOT NULL,
    ServiceTypeId     INT            NOT NULL,
    BranchId          INT            NOT NULL,
    ComplexityRateId  TINYINT        NOT NULL,
    UrgencyRateId     TINYINT        NOT NULL,
    AcceptedAt        DATETIME2(0)   NOT NULL CONSTRAINT DF_Orders_AcceptedAt DEFAULT (SYSDATETIME()),
    PlannedReturnAt   DATETIME2(0)   NOT NULL,
    ReturnedAt        DATETIME2(0)   NULL,
    ItemDescription   NVARCHAR(200)  NOT NULL,
    ComplexityPercent DECIMAL(5,2)   NOT NULL CONSTRAINT DF_Orders_ComplexityPercent DEFAULT (0),
    UrgencyPercent    DECIMAL(5,2)   NOT NULL CONSTRAINT DF_Orders_UrgencyPercent DEFAULT (0),
    DiscountPercent   DECIMAL(5,2)   NOT NULL CONSTRAINT DF_Orders_DiscountPercent DEFAULT (0),
    BasePrice         DECIMAL(10,2)  NOT NULL,
    TotalPrice        DECIMAL(10,2)  NOT NULL,
    Status            NVARCHAR(20)   NOT NULL CONSTRAINT DF_Orders_Status DEFAULT (N'Принят'),
    CreatedByUserId   INT            NULL,
    CONSTRAINT PK_Orders PRIMARY KEY (OrderId),
    CONSTRAINT FK_Orders_Clients FOREIGN KEY (ClientId) REFERENCES dbo.Clients (ClientId),
    CONSTRAINT FK_Orders_ServiceTypes FOREIGN KEY (ServiceTypeId) REFERENCES dbo.ServiceTypes (ServiceTypeId),
    CONSTRAINT FK_Orders_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches (BranchId),
    CONSTRAINT FK_Orders_ComplexityRates FOREIGN KEY (ComplexityRateId) REFERENCES dbo.ComplexityRates (ComplexityRateId),
    CONSTRAINT FK_Orders_UrgencyRates FOREIGN KEY (UrgencyRateId) REFERENCES dbo.UrgencyRates (UrgencyRateId),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users (UserId),
    CONSTRAINT CK_Orders_Status CHECK (Status IN (N'Принят', N'Готов', N'Выдан', N'Отменён')),
    CONSTRAINT CK_Orders_ComplexityPercent CHECK (ComplexityPercent BETWEEN 0 AND 100),
    CONSTRAINT CK_Orders_UrgencyPercent CHECK (UrgencyPercent BETWEEN 0 AND 100),
    CONSTRAINT CK_Orders_DiscountPercent CHECK (DiscountPercent BETWEEN 0 AND 100),
    CONSTRAINT CK_Orders_BasePrice CHECK (BasePrice >= 0),
    CONSTRAINT CK_Orders_TotalPrice CHECK (TotalPrice >= 0),
    CONSTRAINT CK_Orders_Dates CHECK (PlannedReturnAt >= AcceptedAt AND (ReturnedAt IS NULL OR ReturnedAt >= AcceptedAt)),
    CONSTRAINT CK_Orders_Returned CHECK (Status <> N'Выдан' OR ReturnedAt IS NOT NULL),
    CONSTRAINT CK_Orders_Item CHECK (LEN(LTRIM(RTRIM(ItemDescription))) > 0)
);
GO

CREATE INDEX IX_Orders_ClientId ON dbo.Orders (ClientId);
CREATE INDEX IX_Orders_BranchId_AcceptedAt ON dbo.Orders (BranchId, AcceptedAt);
CREATE INDEX IX_Orders_Status ON dbo.Orders (Status);
CREATE INDEX IX_Orders_ServiceTypeId ON dbo.Orders (ServiceTypeId);
GO

-- ---------------------------------------------------------------------
-- 2. Представления для экранных форм и отчётности
-- ---------------------------------------------------------------------

CREATE VIEW dbo.vw_OrderDetails
AS
SELECT  o.OrderId, o.ClientId,
        CONCAT(c.LastName, N' ', c.FirstName, N' ', ISNULL(c.MiddleName, N'')) AS ClientFIO,
        c.Phone, c.IsRegular,
        o.ServiceTypeId, st.Name AS ServiceName, st.ServiceKind,
        o.BranchId, b.Name AS BranchName,
        o.AcceptedAt, o.PlannedReturnAt, o.ReturnedAt, o.Status,
        o.ItemDescription,
        o.BasePrice, o.ComplexityPercent, o.UrgencyPercent, o.DiscountPercent,
        o.TotalPrice,
        cr.Name AS ComplexityName, ur.Name AS UrgencyName,
        o.CreatedByUserId
FROM dbo.Orders o
JOIN dbo.Clients c ON c.ClientId = o.ClientId
JOIN dbo.ServiceTypes st ON st.ServiceTypeId = o.ServiceTypeId
JOIN dbo.Branches b ON b.BranchId = o.BranchId
JOIN dbo.ComplexityRates cr ON cr.ComplexityRateId = o.ComplexityRateId
JOIN dbo.UrgencyRates ur ON ur.UrgencyRateId = o.UrgencyRateId;
GO

CREATE VIEW dbo.vw_BranchStatistics
AS
SELECT  b.BranchId, b.Name AS BranchName,
        COUNT(o.OrderId) AS OrdersCount,
        SUM(CASE WHEN o.Status = N'Выдан' THEN 1 ELSE 0 END) AS IssuedCount,
        SUM(CASE WHEN o.Status = N'Выдан' THEN o.TotalPrice ELSE 0 END) AS Revenue,
        CAST(CASE WHEN COUNT(o.OrderId) = 0 THEN 0
             ELSE SUM(o.TotalPrice) / COUNT(o.OrderId) END AS DECIMAL(10,2)) AS AverageCheck,
        COUNT(DISTINCT CASE WHEN c.IsRegular = 1 THEN c.ClientId END) AS RegularClients
FROM dbo.Branches b
LEFT JOIN dbo.Orders o ON o.BranchId = b.BranchId
LEFT JOIN dbo.Clients c ON c.ClientId = o.ClientId
GROUP BY b.BranchId, b.Name;
GO

-- ---------------------------------------------------------------------
-- 3. Наполнение справочников
-- ---------------------------------------------------------------------

SET IDENTITY_INSERT dbo.Branches ON;
INSERT INTO dbo.Branches (BranchId, Name, Address, Phone) VALUES
    (1, N'Центральный', N'Невский проспект, д. 45', N'+7 (812) 312-45-67'),
    (2, N'Приморский', N'улица Савушкина, д. 12', N'+7 (812) 345-12-89'),
    (3, N'Московский', N'Московский проспект, д. 108', N'+7 (812) 378-90-12');
SET IDENTITY_INSERT dbo.Branches OFF;
GO

SET IDENTITY_INSERT dbo.ServiceTypes ON;
INSERT INTO dbo.ServiceTypes (ServiceTypeId, Name, ServiceKind, BasePrice) VALUES
    (1, N'Химчистка пальто', N'Верхняя одежда', 1200.00),
    (2, N'Химчистка костюма', N'Костюмы', 950.00),
    (3, N'Чистка платья', N'Платья', 800.00),
    (4, N'Химчистка пуховика', N'Верхняя одежда', 1500.00),
    (5, N'Чистка ковра', N'Ковры и текстиль', 600.00),
    (6, N'Химчистка пледа', N'Ковры и текстиль', 700.00),
    (7, N'Удаление сложного пятна', N'Пятновыведение', 450.00),
    (8, N'Аквачистка куртки', N'Верхняя одежда', 1100.00),
    (9, N'Чистка штор', N'Ковры и текстиль', 850.00),
    (10, N'Реставрация кожи', N'Кожа и замша', 1300.00),
    (11, N'Химчистка шубы', N'Кожа и замша', 2500.00),
    (12, N'Чистка мягкой игрушки', N'Прочее', 350.00);
SET IDENTITY_INSERT dbo.ServiceTypes OFF;
GO

INSERT INTO dbo.ComplexityRates (ComplexityRateId, Name, RatePercent) VALUES
    (1, N'Базовая', 0.00),
    (2, N'Повышенная', 15.00),
    (3, N'Высокая', 30.00);
INSERT INTO dbo.UrgencyRates (UrgencyRateId, Name, RatePercent) VALUES
    (1, N'Обычная', 0.00),
    (2, N'Срочная', 25.00),
    (3, N'Экспресс', 50.00);
GO

SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (UserId, Login, PasswordHash, Role, FullName, BranchId) VALUES
    (1, N'admin', N'240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9', N'Администратор', N'Орлова Светлана Викторовна', NULL),
    (2, N'manager', N'866485796CFA8D7C0CF7111640205B83076433547577511D81F8030AE99ECEA5', N'Менеджер', N'Гусев Андрей Николаевич', NULL),
    (3, N'petrova', N'D05771CA16B685FD1996536DACC87525EECBA4C71165CEF26DA45F11DEC7C6AE', N'Приёмщик', N'Петрова Ольга Сергеевна', 1),
    (4, N'sokolov', N'CFDD2B35AAED5BEBBD2E503AACFCA884551F0D81E20383F96ABC6E94B2714796', N'Приёмщик', N'Соколов Денис Игоревич', 2);
SET IDENTITY_INSERT dbo.Users OFF;
GO

SET IDENTITY_INSERT dbo.Clients ON;
INSERT INTO dbo.Clients (ClientId, LastName, FirstName, MiddleName, Phone, IsRegular, CreatedAt) VALUES
    (1, N'Смирнов', N'Алексей', N'Петрович', N'+7 (911) 201-45-67', 0, N'2026-10-10T10:45:00'),
    (2, N'Иванова', N'Мария', N'Сергеевна', N'+7 (921) 315-78-90', 1, N'2026-09-24T10:20:00'),
    (3, N'Кузнецов', N'Дмитрий', N'Андреевич', N'+7 (911) 947-12-33', 1, N'2026-10-01T09:15:00'),
    (4, N'Петрова', N'Елена', N'Викторовна', N'+7 (931) 205-66-41', 0, N'2026-11-05T10:10:00'),
    (5, N'Соколов', N'Игорь', N'Николаевич', N'+7 (911) 870-23-15', 0, N'2026-11-11T00:00:00'),
    (6, N'Морозова', N'Анна', N'Дмитриевна', N'+7 (921) 442-90-18', 0, N'2026-10-08T14:25:00'),
    (7, N'Волков', N'Сергей', N'Александрович', N'+7 (911) 763-34-52', 0, N'2026-10-27T11:55:00'),
    (8, N'Зайцева', N'Ольга', N'Игоревна', N'+7 (931) 118-75-20', 0, N'2026-10-22T12:20:00'),
    (9, N'Лебедев', N'Павел', N'Михайлович', N'+7 (911) 509-88-74', 0, N'2026-11-11T00:00:00'),
    (10, N'Новикова', N'Татьяна', N'Юрьевна', N'+7 (921) 634-21-09', 1, N'2026-09-26T12:05:00'),
    (11, N'Егоров', N'Артём', N'Владимирович', N'+7 (911) 285-47-63', 0, N'2026-11-12T16:40:00'),
    (12, N'Фёдорова', N'Наталья', N'Олеговна', N'+7 (931) 390-56-82', 0, N'2026-10-13T13:50:00'),
    (13, N'Михайлов', N'Роман', N'Евгеньевич', N'+7 (911) 672-19-40', 0, N'2026-11-11T00:00:00'),
    (14, N'Белова', N'Ирина', N'Александровна', N'+7 (921) 803-62-57', 1, N'2026-09-29T15:40:00'),
    (15, N'Григорьев', N'Максим', N'Денисович', N'+7 (911) 456-73-28', 0, N'2026-11-14T10:00:00');
SET IDENTITY_INSERT dbo.Clients OFF;
GO

-- ---------------------------------------------------------------------
-- 4. Демонстрационные заказы
-- ---------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (OrderId, ClientId, ServiceTypeId, BranchId, ComplexityRateId, UrgencyRateId,
    AcceptedAt, PlannedReturnAt, ReturnedAt, ItemDescription, ComplexityPercent, UrgencyPercent, DiscountPercent,
    BasePrice, TotalPrice, Status, CreatedByUserId) VALUES
    (1, 2, 1, 1, 1, 1, N'2026-10-14T10:20:00', N'2026-10-16T18:00:00', N'2026-10-16T19:00:00', N'Пальто шерстяное, бежевое', 0.00, 0.00, 0.00, 1200.00, 1200.00, N'Выдан', 3),
    (2, 10, 4, 1, 1, 1, N'2026-10-16T12:05:00', N'2026-10-18T18:00:00', N'2026-10-18T19:00:00', N'Пуховик женский, чёрный', 0.00, 0.00, 0.00, 1500.00, 1500.00, N'Выдан', 3),
    (3, 14, 3, 2, 2, 1, N'2026-10-19T15:40:00', N'2026-10-21T18:00:00', N'2026-10-21T19:00:00', N'Платье вечернее, тёмно-синее', 15.00, 0.00, 0.00, 800.00, 920.00, N'Выдан', 4),
    (4, 3, 11, 1, 2, 1, N'2026-10-21T09:15:00', N'2026-10-23T18:00:00', N'2026-10-23T19:00:00', N'Шуба из овчины', 15.00, 0.00, 0.00, 2500.00, 2875.00, N'Выдан', 3),
    (5, 10, 6, 1, 1, 1, N'2026-10-23T16:30:00', N'2026-10-25T18:00:00', N'2026-10-25T19:00:00', N'Плед шерстяной, 200×150', 0.00, 0.00, 0.00, 700.00, 700.00, N'Выдан', 3),
    (6, 2, 2, 1, 2, 1, N'2026-10-26T11:10:00', N'2026-10-28T18:00:00', N'2026-10-28T19:00:00', N'Костюм деловой, серый', 15.00, 0.00, 0.00, 950.00, 1092.50, N'Выдан', 3),
    (7, 6, 4, 2, 2, 2, N'2026-10-28T14:25:00', N'2026-10-30T18:00:00', N'2026-10-30T19:00:00', N'Пуховик мужской, хаки', 15.00, 25.00, 0.00, 1500.00, 2100.00, N'Выдан', 4),
    (8, 1, 1, 1, 1, 1, N'2026-10-30T10:45:00', N'2026-11-01T18:00:00', N'2026-11-01T19:00:00', N'Пальто драповое, чёрное', 0.00, 0.00, 0.00, 1200.00, 1200.00, N'Выдан', 3),
    (9, 12, 7, 3, 3, 1, N'2026-11-02T13:50:00', N'2026-11-05T18:00:00', N'2026-11-05T19:00:00', N'Костюм с пятном от масла', 30.00, 0.00, 0.00, 450.00, 585.00, N'Выдан', 1),
    (10, 14, 9, 2, 1, 1, N'2026-11-04T09:30:00', N'2026-11-06T18:00:00', N'2026-11-06T19:00:00', N'Шторы тюлевые, 3 полотна', 0.00, 0.00, 0.00, 850.00, 850.00, N'Выдан', 4),
    (11, 10, 5, 1, 2, 1, N'2026-11-06T15:05:00', N'2026-11-08T18:00:00', N'2026-11-08T19:00:00', N'Ковёр шерстяной, 3×2 м', 15.00, 0.00, 3.00, 600.00, 669.30, N'Выдан', 3),
    (12, 3, 2, 1, 1, 1, N'2026-11-09T10:40:00', N'2026-11-11T18:00:00', N'2026-11-11T19:00:00', N'Костюм тройка, тёмно-синий', 0.00, 0.00, 0.00, 950.00, 950.00, N'Выдан', 3),
    (13, 8, 3, 2, 2, 2, N'2026-11-11T12:20:00', N'2026-11-13T18:00:00', N'2026-11-13T19:00:00', N'Платье свадебное, айвори', 15.00, 25.00, 0.00, 800.00, 1120.00, N'Выдан', 4),
    (14, 2, 6, 1, 1, 1, N'2026-11-13T17:15:00', N'2026-11-15T18:00:00', N'2026-11-15T19:00:00', N'Плед кашемировый', 0.00, 0.00, 3.00, 700.00, 679.00, N'Выдан', 3),
    (15, 7, 8, 3, 2, 1, N'2026-11-16T11:55:00', N'2026-11-18T18:00:00', N'2026-11-18T19:00:00', N'Куртка спортивная, синяя', 15.00, 0.00, 0.00, 1100.00, 1265.00, N'Выдан', 1),
    (16, 10, 1, 1, 2, 1, N'2026-11-18T09:50:00', N'2026-11-20T18:00:00', N'2026-11-20T19:00:00', N'Пальто зимнее, с меховой отделкой', 15.00, 0.00, 3.00, 1200.00, 1338.60, N'Выдан', 3),
    (17, 14, 2, 2, 1, 2, N'2026-11-20T14:35:00', N'2026-11-22T18:00:00', N'2026-11-22T19:00:00', N'Костюм брючный, бежевый', 0.00, 25.00, 3.00, 950.00, 1151.88, N'Выдан', 4),
    (18, 1, 7, 1, 2, 1, N'2026-11-23T16:20:00', N'2026-11-25T18:00:00', N'2026-11-25T19:00:00', N'Рубашка с пятном от вина', 15.00, 0.00, 0.00, 450.00, 517.50, N'Выдан', 3),
    (19, 4, 5, 3, 1, 1, N'2026-11-25T10:10:00', N'2026-11-27T18:00:00', N'2026-11-27T19:00:00', N'Ковёр синтетический, 2×1,5 м', 0.00, 0.00, 0.00, 600.00, 600.00, N'Выдан', 1),
    (20, 10, 3, 1, 3, 1, N'2026-11-27T13:05:00', N'2026-11-30T18:00:00', N'2026-11-30T19:00:00', N'Платье шёлковое с вышивкой', 30.00, 0.00, 3.00, 800.00, 1008.80, N'Выдан', 3),
    (21, 3, 7, 1, 3, 2, N'2026-11-29T15:45:00', N'2026-12-02T18:00:00', N'2026-12-02T19:00:00', N'Пиджак с застарелым пятном', 30.00, 25.00, 3.00, 450.00, 676.58, N'Выдан', 3),
    (22, 6, 9, 2, 1, 1, N'2026-12-01T09:25:00', N'2026-12-03T18:00:00', N'2026-12-03T19:00:00', N'Шторы плотные, 2 полотна', 0.00, 0.00, 0.00, 850.00, 850.00, N'Выдан', 4),
    (23, 11, 4, 3, 2, 1, N'2026-12-02T16:40:00', N'2026-12-04T18:00:00', N'2026-12-04T19:00:00', N'Пуховик подростковый', 15.00, 0.00, 0.00, 1500.00, 1725.00, N'Выдан', 1),
    (24, 10, 10, 1, 2, 2, N'2026-12-03T11:30:00', N'2026-12-05T18:00:00', N'2026-12-05T19:00:00', N'Куртка кожаная, коричневая', 15.00, 25.00, 3.00, 1300.00, 1765.40, N'Выдан', 3),
    (25, 15, 3, 2, 1, 1, N'2026-12-04T10:00:00', N'2026-12-06T18:00:00', NULL, N'Платье летнее, клиент отказался', 0.00, 0.00, 0.00, 800.00, 800.00, N'Отменён', 4),
    (26, 2, 4, 1, 1, 2, N'2026-12-04T14:15:00', N'2026-12-06T18:00:00', N'2026-12-06T19:00:00', N'Пуховик женский, белый', 0.00, 25.00, 3.00, 1500.00, 1818.75, N'Выдан', 3),
    (27, 14, 8, 2, 1, 1, N'2026-12-05T09:40:00', N'2026-12-07T18:00:00', NULL, N'Куртка демисезонная, графит', 0.00, 0.00, 3.00, 1100.00, 1067.00, N'Готов', 4),
    (28, 10, 11, 1, 2, 1, N'2026-12-05T15:20:00', N'2026-12-07T18:00:00', NULL, N'Полушубок из мутона', 15.00, 0.00, 3.00, 2500.00, 2788.75, N'Готов', 3),
    (29, 3, 1, 1, 1, 1, N'2026-12-06T10:30:00', N'2026-12-08T18:00:00', NULL, N'Пальто классическое, графит', 0.00, 0.00, 3.00, 1200.00, 1164.00, N'Принят', 3),
    (30, 7, 2, 3, 2, 2, N'2026-12-07T12:10:00', N'2026-12-09T18:00:00', NULL, N'Костюм свадебный, кремовый', 15.00, 25.00, 0.00, 950.00, 1330.00, N'Принят', 1),
    (31, 8, 6, 2, 1, 1, N'2026-12-08T11:45:00', N'2026-12-10T18:00:00', NULL, N'Плед полушерстяной', 0.00, 0.00, 0.00, 700.00, 700.00, N'Принят', 4),
    (32, 12, 1, 3, 3, 2, N'2026-12-08T16:05:00', N'2026-12-11T18:00:00', NULL, N'Пальто с пятнами от реагентов', 30.00, 25.00, 0.00, 1200.00, 1860.00, N'Принят', 1);
SET IDENTITY_INSERT dbo.Orders OFF;
GO

DBCC CHECKIDENT (N'dbo.Branches', RESEED);
DBCC CHECKIDENT (N'dbo.Clients', RESEED);
DBCC CHECKIDENT (N'dbo.ServiceTypes', RESEED);
DBCC CHECKIDENT (N'dbo.Users', RESEED);
DBCC CHECKIDENT (N'dbo.Orders', RESEED);
GO

-- ---------------------------------------------------------------------
-- 5. Контрольные запросы
-- ---------------------------------------------------------------------
DECLARE @clients INT = (SELECT COUNT(*) FROM dbo.Clients);
DECLARE @orders INT = (SELECT COUNT(*) FROM dbo.Orders);
DECLARE @revenue DECIMAL(12,2) = (SELECT SUM(TotalPrice) FROM dbo.Orders WHERE Status = N'Выдан');
PRINT N'Количество клиентов: ' + CAST(@clients AS NVARCHAR(10));
PRINT N'Количество заказов: ' + CAST(@orders AS NVARCHAR(10));
PRINT N'Выручка по выданным заказам: ' + CAST(@revenue AS NVARCHAR(30));
GO

SELECT * FROM dbo.vw_BranchStatistics ORDER BY BranchId;
GO
IF DB_ID(N'ЧистаяПланета') IS NULL 
    CREATE DATABASE [ЧистаяПланета];
GO
USE [ЧистаяПланета];
GO

CREATE TABLE Партнеры (
    ID_Партнера INT IDENTITY(1,1) PRIMARY KEY,
    Тип NVARCHAR(30),
    Наименование NVARCHAR(150),
    Юр_адрес NVARCHAR(150),
    ИНН NVARCHAR(12),
    ФИО_руководителя NVARCHAR(150),
    Номер_телефона NVARCHAR(32),
    Почта NVARCHAR(120),
    Логотип NVARCHAR(200),
    Рейтинг DECIMAL(3,2)
);

CREATE TABLE Сотрудники (
    ID_Сотрудника INT IDENTITY(1,1) PRIMARY KEY,
    Логин NVARCHAR(60),
    Пароль VARBINARY(256),
    Роль NVARCHAR(40),
    ФИО NVARCHAR(150),
    Номер_телефона NVARCHAR(32),
    Почта NVARCHAR(120),
    Дата_рождения DATE,
    Паспорт NVARCHAR(20),
    Допуск_к_химии BIT
);

CREATE TABLE Заказы (
    ID_Заказа INT IDENTITY(1,1) PRIMARY KEY,
    ID_Партнера INT NOT NULL FOREIGN KEY REFERENCES Партнеры(ID_Партнера),
    Дата_заказа DATE,
    Статус NVARCHAR(20),
    ID_Сотрудника INT FOREIGN KEY REFERENCES Сотрудники(ID_Сотрудника)
);

CREATE TABLE Услуги (
    ID_Услуги INT IDENTITY(1,1) PRIMARY KEY,
    Тип NVARCHAR(40),
    Наименование NVARCHAR(150),
    Цена DECIMAL(12,2),
    Норма_времени DECIMAL(6,2)
);

CREATE TABLE Состав_заказа (
    ID_Позиции INT IDENTITY(1,1) PRIMARY KEY,
    ID_Заказа INT NOT NULL FOREIGN KEY REFERENCES Заказы(ID_Заказа),
    ID_Услуги INT NOT NULL FOREIGN KEY REFERENCES Услуги(ID_Услуги),
    Цена DECIMAL(12,2),
    Количество INT
);

CREATE TABLE Материалы (
    ID_Материала INT IDENTITY(1,1) PRIMARY KEY,
    Тип NVARCHAR(40),
    Наименование NVARCHAR(150),
    Количество DECIMAL(12,2),
    Цена DECIMAL(12,2),
    Остаток DECIMAL(12,2)
);

CREATE TABLE Нормы_материалов (
    ID_Нормы INT IDENTITY(1,1) PRIMARY KEY,
    ID_Услуги INT NOT NULL FOREIGN KEY REFERENCES Услуги(ID_Услуги),
    ID_Материала INT NOT NULL FOREIGN KEY REFERENCES Материалы(ID_Материала),
    Норма DECIMAL(12,3)
);

CREATE TABLE Поставщики (
    ID_Поставщика INT IDENTITY(1,1) PRIMARY KEY,
    Тип NVARCHAR(40),
    Наименование NVARCHAR(150),
    ИНН NVARCHAR(12)
);

CREATE TABLE Поставки (
    ID_Поставки INT IDENTITY(1,1) PRIMARY KEY,
    ID_Поставщика INT NOT NULL FOREIGN KEY REFERENCES Поставщики(ID_Поставщика),
    ID_Сотрудника INT FOREIGN KEY REFERENCES Сотрудники(ID_Сотрудника),
    Статус NVARCHAR(20),
    Цена DECIMAL(12,2),
    Дата_поставки DATE
);

CREATE TABLE Состав_поставки (
    ID_Товара INT IDENTITY(1,1) PRIMARY KEY,
    ID_Поставки INT NOT NULL FOREIGN KEY REFERENCES Поставки(ID_Поставки),
    ID_Материала INT NOT NULL FOREIGN KEY REFERENCES Материалы(ID_Материала),
    Количество DECIMAL(12,3),
    Цена DECIMAL(12,2)
);

CREATE TABLE Оплата (
    ID_Оплаты INT IDENTITY(1,1) PRIMARY KEY,
    ID_Поставки INT NOT NULL FOREIGN KEY REFERENCES Поставки(ID_Поставки),
    Дата DATE,
    Сумма DECIMAL(14,2)
);
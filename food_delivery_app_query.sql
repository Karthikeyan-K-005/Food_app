create database FoodDeliveryDb;
use FoodDeliveryDb;

--user table
CREATE TABLE Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    Name NVARCHAR(100) NOT NULL,

    Email NVARCHAR(150) UNIQUE NOT NULL,

    Password NVARCHAR(100) NOT NULL,

    Role NVARCHAR(20) NOT NULL
);

--food table
CREATE TABLE Foods
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    Name NVARCHAR(100) NOT NULL,

    Price INT NOT NULL
);

--orders table
CREATE TABLE Orders
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    CustomerId INT NOT NULL,

    FoodId INT NOT NULL,

    Quantity INT NOT NULL,

    Status NVARCHAR(50) DEFAULT 'Pending',

    FOREIGN KEY (CustomerId) REFERENCES Users(Id),

    FOREIGN KEY (FoodId) REFERENCES Foods(Id)
);

--insert users
INSERT INTO Users (Name, Email, Password, Role)
VALUES
('Admin', 'admin@mail.com', 'admin123', 'Admin'),

('Staff1', 'staff@mail.com', 'staff123', 'Staff'),

('Customer1', 'customer@mail.com', 'cust123', 'Customer');

select * from Users;
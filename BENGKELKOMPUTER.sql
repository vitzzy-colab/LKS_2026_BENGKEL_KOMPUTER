CREATE DATABASE BENGKEL_KOMPUTER;
USE BENGKEL_KOMPUTER;

CREATE TABLE Users (
	UserID INT PRIMARY KEY IDENTITY(1,1),
	Username VARCHAR(50) NOT NULL UNIQUE,
	Password VARCHAR(64) NOT NULL,
	Role VARCHAR(20) CHECK (Role IN('Admin','User')) NOT NULL
);

CREATE TABLE Customers (
	CustomerID INT PRIMARY KEY IDENTITY(1,1),
	CustomerName VARCHAR(100) NOT NULL,
	Email VARCHAR(100) NOT NULL UNIQUE,
	Phone VARCHAR(20) NOT NULL
);

CREATE TABLE Technicians (
	TechnicianID INT PRIMARY KEY IDENTITY(1,1),
	TechnicianName VARCHAR(100) NOT NULL,
	Skill VARCHAR(100) NOT NULL,
);

CREATE TABLE Devices (
	DeviceID INT PRIMARY KEY IDENTITY(1,1),
	CustomerID INT NOT NULL,
	DeviceType VARCHAR(50) NOT NULL,
	Brand VARCHAR(50) NOT NULL,
	Complaint VARCHAR(200) NOT NULL,
	FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);

CREATE TABLE Services (
	ServiceID INT PRIMARY KEY IDENTITY(1,1),
	CustomerID INT NOT NULL,
	DeviceID INT NOT NULL,
	TechnicianID INT NOT NULL,
	Status VARCHAR(20) CHECK (Status IN ('Pending', 'In Progress', 'Completed')) NOT NULL,
	Cost DECIMAL(18, 2) NOT NULL,
	ServiceDate DATETIME NOT NULL,
	FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
	FOREIGN KEY (DeviceID) REFERENCES Devices(DeviceID),
	FOREIGN KEY (TechnicianID) REFERENCES Technicians(TechnicianID)
);

INSERT INTO Users (Username, Password, Role) VALUES ('admin1', 'admin123', 'Admin');
INSERT INTO Customers (CustomerName, Email, Phone) VALUES ('Georgeus', 'Georgeus09@gmail.com', '08123212319');
INSERT INTO Techinicians (TechnicianName, Skill) VALUES ('John Doe', 'Laptop Repair');
DELETE FROM Users WHERE Username = 'admin1';
SELECT * FROM Users;
SELECT * FROM Customers;
SELECT * FROM Technicians;
SELECT * FROM Devices;
SELECT * FROM Services;

SELECT CustomerID, CustomerName FROM Customers ORDER BY CustomerID ASC;

ALTER TABLE Services ADD ServiceDate DATETIME NOT NULL;
TRUNCATE TABLE Services;
DROP TABLE Services;

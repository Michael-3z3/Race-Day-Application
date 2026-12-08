USE master;
IF EXISTS (SELECT * FROM sys.databases where name = 'RaceDayDB')
	DROP DATABASE RaceDayDB;
CREATE DATABASE RaceDayDB;

USE RaceDayDB;

--Users Table
IF OBJECT_ID('Users', 'U') IS NOT NULL
    DROP TABLE Users;
CREATE TABLE Users
(
	UserID INT IDENTITY(1,1) PRIMARY KEY,
	UserName NVARCHAR(20) NOT NULL,
	PasswordHash NVARCHAR(255) NOT NULL,
	Role NVARCHAR(20)
		CHECK(Role IN('Admin','Organiser','Participant')) NOT NULL
);

--Organisers Table
IF OBJECT_ID('Organiser', 'U') IS NOT NULL
	DROP TABLE Organiser;
CREATE Table Organiser
(
	OrganiserID INT IDENTITY(100,1) PRIMARY KEY,
	UserID INT NOT NULL,
	FirstName VARCHAR(25) NOT NULL,
	Surname VARCHAR(25) NOT NULL,
	PhoneNumber NVARCHAR(15) NOT NULL,
	CompanyName NVARCHAR(100) NOT NULL,
	Email NVARCHAR(50) NOT NULL,
	FOREIGN KEY(UserID) REFERENCES Users(UserID)
);

--Participant Table
IF OBJECT_ID('Participant','U') IS NOT NULL
	DROP TABLE Participant;
CREATE TABLE Participant
(
	ParticipantID INT IDENTITY(200,1) PRIMARY KEY,
	UserID INT NOT NULL,
	FirstName VARCHAR(25) NOT NULL,
	Surname VARCHAR(25) NOT NULL,
	PhoneNumber NVARCHAR(15) NOT NULL,
	Email NVARCHAR(50) NOT NULL,
	Gender CHAR(1)
		CHECK(Gender IN('M','F')) NOT NULL,
	Foreign key(UserID) REFERENCES Users(UserID)
);

--Location Table
IF OBJECT_ID('Location','U') IS NOT NULL
	DROP TABLE Location;
CREATE TABLE Location
(
	LocationID INT IDENTITY(300,1) PRIMARY KEY,
	MeetingPoint NVARCHAR(300) NOT NULL,
	StartingPoint NVARCHAR(300) NOT NULL,
	EndingPoint NVARCHAR(300) NOT NULL,
	TotalDistanceInKm INT NOT NULL,
	MaxParticipants INT NOT NULL
);

--Event Table
IF OBJECT_ID('Event','U') IS NOT NULL
	DROP TABLE Event;
CREATE TABLE Event
(
	EventID INT IDENTITY(400,1) PRIMARY KEY,
	OrganiserID INT NOT NULL,
	EventName NVARCHAR(100) NOT NULL,
	Description NVARCHAR(500),
	EventDate DATETIME NOT NULL,
	FOREIGN KEY (OrganiserID) REFERENCES Organiser(OrganiserID)
);

--Category Table
IF OBJECT_ID('Category', 'U') IS NOT NULL DROP TABLE Category;
CREATE TABLE Category
(
	CategoryID INT IDENTITY(800,1) PRIMARY KEY,
	CategoryName NVARCHAR(15) NOT NULL,
	TransportType NVARCHAR(20)
		CHECK (TransportType IN ('BikeRace','CarRace','FootRace','Walking','Swimming', 'Mixed')) NOT NULL
);

--EventCategories Table
IF OBJECT_ID('EventCategories', 'U') IS NOT NULL DROP TABLE EventCategories;
CREATE TABLE EventCategories
(
	EventCategoriesID INT IDENTITY(900,1) PRIMARY KEY,
	EventID INT NOT NULL,
	CategoryID INT NOT NULL,
	DateOfCreation DATETIME NOT NULL,
	FOREIGN KEY (EventID) references Event(EventID),
	FOREIGN KEY (CategoryID) references Category(CategoryID)
);

--Enrollment Table
IF OBJECT_ID('Enrollment','U') IS NOT NULL
	DROP TABLE Enrollment;
CREATE TABLE Enrollment
(
	EnrollmentID INT IDENTITY(500,1) PRIMARY KEY,
	ParticipantID INT NOT NULL,
	EventCategoriesID INT NOT NULL,
	EnrollmentDate DATETIME NOT NULL,
	FOREIGN KEY (ParticipantID) REFERENCES Participant(ParticipantID),
	FOREIGN KEY (EventCategoriesID) REFERENCES EventCategories(EventCategoriesID),
	CONSTRAINT Unique_ParticipantToEvent UNIQUE (ParticipantID, EventCategoriesID)
);

--Booking table
IF OBJECT_ID('Booking','U') IS NOT NULL
	DROP TABLE Booking;
CREATE TABLE Booking
(
	BookingID INT IDENTITY(600,1) PRIMARY KEY,
	EventID INT NOT NULL,
	LocationID INT NOT NULL,
	BookingDate DATETIME NOT NULL,
	FOREIGN KEY (EventID) REFERENCES Event(EventID),
	Foreign key(LocationID) REFERENCES Location(LocationID),
	CONSTRAINT Unique_EventToLocation UNIQUE(EventID, LocationID)
);

--Result Table
IF OBJECT_ID('Result','U') IS NOT NULL
	DROP TABLE Result;
CREATE TABLE Result
(
	ResultID INT IDENTITY(700,1) PRIMARY KEY,
	EnrollmentID INT NOT NULL,
	RaceTimeInMins INT NOT NULL,
	Position INT NOT NULL,
	FOREIGN KEY (EnrollmentID) REFERENCES Enrollment(EnrollmentID),
	CONSTRAINT Unique_ResultPerEnrollment UNIQUE (EnrollmentID)
);

--------------------------------INSERTING OF DUMMY DATA-------------------------------------
INSERT INTO Users (UserName, PasswordHash, Role)
VALUES 
('admin01', 'hashedpass123', 'Admin'),
('org01', 'hashedpass456', 'Organiser'),
('part01', 'hashedpass789', 'Participant');

-- Organisers Table
INSERT INTO Organiser (UserID, FirstName, Surname, PhoneNumber, CompanyName, Email)
VALUES
(2, 'John', 'Smith', '0712345678', 'RaceMasters Inc', 'john.smith@racemasters.com'),
(2, 'Emily', 'Brown', '0723456789', 'SpeedEvents Ltd', 'emily.brown@speedevents.com'),
(2, 'David', 'Miller', '0751234567', 'FastTrack Events', 'david.miller@fasttrack.com'),
(2, 'Sophia', 'Nguyen', '0762345678', 'Marathon Masters', 'sophia.nguyen@marathonmasters.com');

-- Participant Table
INSERT INTO Participant (UserID, FirstName, Surname, PhoneNumber, Email, Gender)
VALUES
(3, 'Michael', 'Johnson', '0734567890', 'michael.johnson@email.com', 'M'),
(3, 'Sarah', 'Williams', '0745678901', 'sarah.williams@email.com', 'F'),
(3, 'James', 'Taylor', '0773456789', 'james.taylor@email.com', 'M'),
(3, 'Olivia', 'Martins', '0784567890', 'olivia.martins@email.com', 'F');

-- Location Table
INSERT INTO Location (MeetingPoint, StartingPoint, EndingPoint, TotalDistanceInKm, MaxParticipants)
VALUES
('City Park', 'Main Gate', 'River Bridge', 10, 100),
('Town Square', 'Clock Tower', 'Hilltop', 5, 50),
('Green Stadium', 'Gate A', 'Finish Line', 15, 200),
('Beachfront', 'Pier Entrance', 'Lighthouse', 8, 120);

-- Event Table
INSERT INTO Event (OrganiserID, EventName, Description, EventDate)
VALUES 
(101, 'City Marathon', 'Annual marathon through downtown', '2026-11-20'),
(102, 'Charity Cycle', 'Cycling event for fundraising', '2026-12-05');

--Category Table
INSERT INTO Category (CategoryName, TransportType)
VALUES 
('Marathon', 'Mixed'),
('Cycling', 'BikeRace'),
('Triathlon', 'FootRace');

-- EventCategories Table
INSERT INTO EventCategories (EventID, CategoryID, DateOfCreation)
VALUES 
(400, 800, '2026-10-01'), -- City Marathon → Marathon
(401, 801, '2026-10-02'), -- Charity Cycle → Cycling
(400, 802, '2026-10-03'); -- City Marathon → Triathlon

--Enrollment Table
INSERT INTO Enrollment (ParticipantID, EventCategoriesID, EnrollmentDate)
VALUES 
(201, 900, '2026-10-10'), -- Participant 201 in City Marathon
(202, 901, '2026-10-11'), -- Participant 202 in Charity Cycle
(203, 902, '2026-10-12'); -- Participant 203 in City Marathon Triathlon

--Booking Table
INSERT INTO Booking(EventID, LocationID, BookingDate)
VALUES
    (400, 303, '2026-10-02'), -- City Marathon at Location 303
    (400, 302, '2027-10-03'), -- City Marathon at Location 304
    (400, 301, '2028-10-10'); -- City Marathon at Location 301

--Result Table
INSERT INTO Result (EnrollmentID, RaceTimeInMins, Position)
VALUES 
(500, 240, 1), -- Participant 201 finished City Marathon in 240 mins, 1st place
(501, 180, 2), -- Participant 202 finished Charity Cycle in 180 mins, 2nd place
(502, 360, 3); -- Participant 203 finished Triathlon in 360 mins, 3rd place

Select * FROM Result;
Select * from Booking;
select * from Enrollment;
select * from event;
select * from EventCategories;
select * from Category;
select * from Location;
select * from Participant;
select * from Organiser;
select * from Users;

DROP TABLE Result;
DROP TABLE Booking;
DROP TABLE Enrollment;
DROP TABLE EventCategories;
DROP TABLE Event;
DROP TABLE Category;
DROP TABLE Location;
DROP TABLE Participant;
DROP TABLE Organiser;
DROP TABLE Users;

delete from dbo.Organiser where UserID = '5';
delete from dbo.Users where UserName = 'Organiser';
delete from dbo.Users where UserName = 'Participant'
delete from dbo.Users where UserName = 'Michael';
DBCC CHECKIDENT (users, RESEED, 3);
-- Table for the 'Car' model
CREATE TABLE Cars (
                      LicensePlate NVARCHAR(50) PRIMARY KEY, -- Using LicensePlate as the unique ID
                      Name NVARCHAR(100) NOT NULL,
                      Model NVARCHAR(100) NOT NULL,
                      Year INT NOT NULL,
                      Seats INT NOT NULL,
                      Horsepower INT NOT NULL,
                      DailyRate DECIMAL(18, 2) NOT NULL, -- Precision for currency
                      IsAvailable BIT NOT NULL DEFAULT 1 -- 1 for True, 0 for False
);

-- Table for the 'User' model
CREATE TABLE Users (
                       Id NVARCHAR(50) PRIMARY KEY, -- Guid stored as string
                       FullName NVARCHAR(100) NOT NULL,
                       PhoneNumber NVARCHAR(20),
                       DrivingLicenseNumber NVARCHAR(50) NOT NULL UNIQUE, -- Added UNIQUE constraint
                       Email NVARCHAR(100)
);

-- Table for the 'RentContract' model
CREATE TABLE RentContracts (
                               ContractId NVARCHAR(50) PRIMARY KEY,
                               CarLicensePlate NVARCHAR(50) NOT NULL, -- Foreign Key to Cars
                               UserId NVARCHAR(50) NOT NULL,          -- Foreign Key to Users
                               StartDate DATETIME NOT NULL,
                               EndDate DATETIME NOT NULL,
                               TotalPrice DECIMAL(18, 2) NOT NULL,

    -- Relationships
                               FOREIGN KEY (CarLicensePlate) REFERENCES Cars(LicensePlate),
                               FOREIGN KEY (UserId) REFERENCES Users(Id)
);
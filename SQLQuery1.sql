ALTER TABLE Complaint ADD IsActive BIT DEFAULT 1;
UPDATE Complaint SET IsActive = 1;
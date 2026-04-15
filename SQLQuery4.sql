ALTER TABLE [dbo].[Complaint] ADD
    [IsActive] BIT NOT NULL DEFAULT 1,
    [ResolutionRemarks] NVARCHAR(500) NULL,
    [ResolutionDate] DATETIME NULL,
    [UpdatedAt] DATETIME NULL;
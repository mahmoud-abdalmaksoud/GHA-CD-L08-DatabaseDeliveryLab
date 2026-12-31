-- =============================================================================
-- TEST REFERENCE DATA — STAGING ONLY! (CD Ch.12 pp. 339-341)
-- NEVER execute this file against Production!
-- =============================================================================
USE [TicketFlowDb];
GO

DECLARE @TechCategoryId INT = (SELECT TOP 1 Id FROM dbo.EventCategories WHERE Code = N'TECH');

IF @TechCategoryId IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM dbo.Events WHERE Title = N'[STAGING-SEED] Baseline DevOps Workshop')
BEGIN
    INSERT INTO dbo.Events (Title, Price, CategoryId, CreatedAtUtc)
    VALUES (N'[STAGING-SEED] Baseline DevOps Workshop', 49.00, @TechCategoryId, SYSUTCDATETIME());
END
GO

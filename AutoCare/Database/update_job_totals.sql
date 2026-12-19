USE AutoCareDB;
GO

IF EXISTS (SELECT 1 FROM dbo.Jobs WHERE JobID = 10)
   AND NOT EXISTS (SELECT 1 FROM dbo.JobParts WHERE JobID = 10 AND PartID = 1)
    INSERT INTO dbo.JobParts (JobID, PartID, Quantity, UnitPrice) VALUES (10, 1, 1, 300);

IF EXISTS (SELECT 1 FROM dbo.Jobs WHERE JobID = 11)
   AND NOT EXISTS (SELECT 1 FROM dbo.JobParts WHERE JobID = 11 AND PartID = 2)
    INSERT INTO dbo.JobParts (JobID, PartID, Quantity, UnitPrice) VALUES (11, 2, 1, 700);
GO

SELECT j.JobID, j.ServicePrice, ISNULL(SUM(jp.Quantity * jp.UnitPrice), 0) AS PartsTotal, j.TotalAmount
FROM dbo.Jobs j
LEFT JOIN dbo.JobParts jp ON jp.JobID = j.JobID
GROUP BY j.JobID, j.ServicePrice, j.TotalAmount
HAVING j.ServicePrice + ISNULL(SUM(jp.Quantity * jp.UnitPrice), 0) <> j.TotalAmount;
GO

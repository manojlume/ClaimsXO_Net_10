SET QUOTED_IDENTIFIER ON
GO

UPDATE claim
SET claim.Processed = 'TBD'
FROM Claim claim
LEFT JOIN Client client ON client.TPAId = claim.TPAId
    AND client.CarrierId = claim.CarrierId
    AND client.EIN = claim.EIN
	AND client.TargetSystem = 'Alegeus'
WHERE 
	claim.TPAId = 'GDI' 
	AND claim.Processed is null
    AND claim.ProcessedDate IS NULL
	and claim.ServiceFrom >= client.StartDate 
	and claim.ServiceFrom <= client.RunOutDate 
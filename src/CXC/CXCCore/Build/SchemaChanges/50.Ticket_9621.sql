--Adding Indexes in ClaimsXO db to prevent timeout issues during post validation of claims on Mondays when the volume of HSAB Claims is high.


CREATE NONCLUSTERED INDEX IDX_EligibilitySubscriberSSNId
ON dbo.Eligibility (TPAId, SubscriberSSN, Id DESC)
INCLUDE (TargetSystem, SubscriberFirstName, SubscriberLastName)
GO

CREATE NONCLUSTERED INDEX IDX_ClaimProcessedPayorId
ON dbo.Claim (TPAId, Processed, PayorId)
GO

CREATE NONCLUSTERED INDEX IDX_EligibilityEINSSN
ON dbo.Eligibility (TPAId, EIN, SubscriberSSN)
GO

CREATE NONCLUSTERED INDEX IDX_ClaimEINPayorIdProcessed
ON dbo.Claim (TPAId, EIN, PayorId, Processed)
GO

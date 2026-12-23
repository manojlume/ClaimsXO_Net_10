--Adding Indexes in ClaimsXO db to prevent timeout issues in portal


CREATE NONCLUSTERED INDEX [IDX_Owner_Include_Channel_CrossoverDate]
ON [dbo].[Claim] ([CarrierId],[TPAId],[Owner])
INCLUDE ([ServiceType],[CrossOverDate])
GO


CREATE NONCLUSTERED INDEX [IDX_Owner_Include_ReimbursementType_CrossoverDate]
ON [dbo].[Claim] ([CarrierId],[TPAId],[Owner])
INCLUDE ([ReimbursementType],[CrossOverDate])


CREATE NONCLUSTERED INDEX [IDX_Include_Amounts_CrossoverDate_Processed>]
ON [dbo].[Claim] ([CarrierId],[TPAId])
INCLUDE ([TotalPatientLiability],[Copay],[Deductible],[CoIns],[OverBeyond],[NotCovered],[CrossOverDate],[Processed])
GO

CREATE NONCLUSTERED INDEX [IDX_Channel_Include_Amounts_CrossoverDate_SSN_EIN_Processed]
ON [dbo].[Claim] ([CarrierId],[TPAId],[ServiceType])
INCLUDE ([Copay],[Deductible],[CoIns],[OverBeyond],[NotCovered],[CrossOverDate],[PayorId],[EIN],[Processed])
GO

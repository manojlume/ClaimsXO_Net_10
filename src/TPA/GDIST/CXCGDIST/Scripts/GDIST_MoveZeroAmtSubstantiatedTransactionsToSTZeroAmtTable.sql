
SET IDENTITY_INSERT dbo.STZeroAmt ON;
Insert into STZeroAmt ([Id]
      ,[TPAId]
      ,[TransactionId]
      ,[TPAParentTransactionId]
      ,[TPATransactionId]
      ,[CarrierId]
      ,[Channel]
      ,[EIN]
      ,[ConsolidatedClaimId]
      ,[ClaimNumber]
      ,[Amt]
      ,[Status]
      ,[IsDeleted]
      ,[LastUpdatedDate]
      ,[MatchingRule]
      ,[SubstantiationOrder])
select [Id]
      ,[TPAId]
      ,[TransactionId]
      ,[TPAParentTransactionId]
      ,[TPATransactionId]
      ,[CarrierId]
      ,[Channel]
      ,[EIN]
      ,[ConsolidatedClaimId]
      ,[ClaimNumber]
      ,[Amt]
      ,[Status]
      ,[IsDeleted]
      ,[LastUpdatedDate]
      ,[MatchingRule]
      ,[SubstantiationOrder] from SubstantiatedTransaction where TPAId='$(TpaId)' and amt=0

SET IDENTITY_INSERT dbo.STZeroAmt OFF;

delete from SubstantiatedTransaction where TPAId='$(TpaId)' and amt=0
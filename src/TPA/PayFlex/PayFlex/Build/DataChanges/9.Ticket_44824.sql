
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
      ,[SubstantiationOrder] from SubstantiatedTransaction where TPAId='PayFlex' and amt=0

SET IDENTITY_INSERT dbo.STZeroAmt OFF;


delete from SubstantiatedTransaction where TPAId='PayFlex' and amt=0


-- Ticket#44824
-- add delete statements (in ClaimsXO dbdeploy data sqls) for DBExtract db  but leave them commented out, since we do not have support deploy sqls in DataExtraction today.
-- DataExtract query 

-- delete from SubstantiatedTransactionsData where TPAId='PayFlex' and MatchedAmount=0
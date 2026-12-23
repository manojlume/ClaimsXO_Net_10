SET QUOTED_IDENTIFIER ON
GO
 

update DebitCardTransaction set Status = null , LastUpdatedDate = null
where TPAId = '$(TpaId)'		
and Status  = 'NOSUBSTANT'
and exists 
( 
	select 1 from eligibility e 
	where e.TPAId = DebitCardTransaction.TPAId 
	and e.FilterType = 'Substantiation' 
	and e.EIN = DebitCardTransaction.EIN 
	and e.SubscriberSSN = DebitCardTransaction.ParticipantSSN 
	and e.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate
	and e.GracePeriodEndDate >= DebitCardTransaction.TransactionDate 
 ) 
GO


update DebitCardTransaction set Status = null, LastUpdatedDate = null
where TPAId ='$(TpaId)'
and Status = 'INVGRP'
and exists ( select 1 from Eligibility where TPAId = '$(TpaId)'	and FilterType = 'Substantiation'  and EIN = DebitCardTransaction.EIN )
GO 

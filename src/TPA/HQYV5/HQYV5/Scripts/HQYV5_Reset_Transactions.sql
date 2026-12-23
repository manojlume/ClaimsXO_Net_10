SET QUOTED_IDENTIFIER ON
GO
 

update DebitCardTransaction set Status = null , LastUpdatedDate=null
where TPAId='HQYV5'		
and Status  = 'NOSUBSTANT'
and exists 
( 
	select 1 from eligibility e 
	where e.filterType = 'Substantiation' 
	and e.TPAId = DebitCardTransaction.TPAId 
	and e.EIN = DebitCardTransaction.EIN 
	and e.SubscriberSSN = DebitCardTransaction.ParticipantSSN 
	and e.BenefitEffectiveDate <= DebitCardTransaction.TransactionDate
	and e.GracePeriodEndDate >= DebitCardTransaction.TransactionDate 
 ) 
GO


update DebitCardTransaction set Status=null, LastUpdatedDate=null
where TPAId='HQYV5'
and Status ='INVGRP'
and exists (select 1 from Eligibility where  TPAId='HQYV5'and  EIN=DebitCardTransaction.EIN)
GO 

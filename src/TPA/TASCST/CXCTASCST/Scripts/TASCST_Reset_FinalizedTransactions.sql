SET QUOTED_IDENTIFIER ON
GO
 

update FinalizedTransaction set Status = null , LastUpdatedDateTime=null
where TPAId='TASCST'		
and [Status] = 'INELIGIBLE'
and DATEADD(week,-2,getdate()) <= CrossOverDate
and exists ( 
                            select 1 from Eligibility e 
                            left join DebitCardTransaction dt on ( 
                                     dt.TPAId = e.TPAId and dt.EIN = e.EIN and dt.ParticipantSSN = e.SubscriberSSN 
                                     and dt.TransactionDate >= e.BenefitEffectiveDate 
                                     and dt.TransactionDate <= e.GracePeriodEndDate             
                            ) 
                            where e.FilterType = 'Substantiation' 
                            and e.TPAId = FinalizedTransaction.TPAId 
                            and dt.TPATransactionId=FinalizedTransaction.TPATransactionId 
            ) 
GO

update FinalizedTransaction set Status = null , LastUpdatedDateTime=null
where TPAId='TASCST'		
and [Status] = 'MISSING'
and DATEADD(week,-2,getdate()) <= CrossOverDate
and exists (select 1 from DebitCardTransaction dt 
            where dt.TPAId='TASCST'
            and dt.TPATransactionId = FinalizedTransaction.TPATransactionId 
            ) 
GO
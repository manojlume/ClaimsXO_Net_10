SET QUOTED_IDENTIFIER ON
GO
 

update FinalizedClaim set Status = null , LastUpdatedDateTime=null
where TPAId='TASCST'		
and [Status] = 'INELIGIBLE'
and DATEADD(week,-2,getdate()) <= CrossOverDate 
and exists ( 
            select 1 from Eligibility e 
            left join ConsolidatedClaim cc on ( 
                                        cc.TPAId = e.TPAId and cc.EIN = e.EIN and cc.ParticipantSSN = e.SubscriberSSN 
                                        and cc.ServiceFrom >= e.BenefitEffectiveDate 
                                        and cc.ServiceFrom <= e.GracePeriodEndDate 
            ) 
            where e.FilterType = 'Substantiation' 
            and e.TPAId = FinalizedClaim.TPAId 
            and cc.ClaimNumber=FinalizedClaim.ClaimNumber                  
            ) 
GO

update FinalizedClaim set Status = null , LastUpdatedDateTime=null
where TPAId='TASCST'		
and [Status] = 'MISSING'
and DATEADD(week,-2,getdate()) <= CrossOverDate 
and exists (
			select 1 from ConsolidatedClaim cc
            where TPAId='TASCST'
            and cc.ClaimNumber = FinalizedClaim.ClaimNumber
           ) 
GO
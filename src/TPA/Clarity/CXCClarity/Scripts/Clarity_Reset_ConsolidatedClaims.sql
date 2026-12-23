SET QUOTED_IDENTIFIER ON
GO
update ConsolidatedClaim set Status = null, LastUpdatedDate = null 
where Id in ( 
			select Id from ConsolidatedClaim cc
			where cc.TPAId='Clarity'
			and cc.status in ('INVGRP', 'NOSUBSTANT')
			and exists ( select 1 from Eligibility e 
						where e.ein = cc.EIN
						and e.SubscriberSSN = cc.ParticipantSSN
						and (e.BenefitEffectiveDate <= cc.ServiceFrom and e.GracePeriodEndDate >= cc.ServiceFrom)
					   )
			)		   
GO

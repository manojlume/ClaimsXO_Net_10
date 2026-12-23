SET QUOTED_IDENTIFIER ON
GO
--note: we are prefixing 'EIN_' in GroupId to keep track of the fact that this CC record is now group mapped so that we do not 
--inadvertently group map it again in future (and lose original value in case a mapping is found)
update ConsolidatedClaim set  GroupId = 'EIN_' + EIN, EIN = (select distinct GroupId 
															from GroupMap gm 
															where gm.TPAId = '$(TpaId)' 
															and gm.CarrierId = ConsolidatedClaim.CarrierId 
															and gm.EIN = ConsolidatedClaim.EIN ),
								LastUpdatedDate = getDate()
where TPAId = '$(TpaId)'
and (GroupId is null or GroupId not like 'EIN_%')
and Status = 'INVGRP'
and exists (select 1 from GroupMap gm 
			where gm.TPAId = '$(TpaId)' 
			and gm.CarrierId = ConsolidatedClaim.CarrierId
			and gm.EIN = ConsolidatedClaim.EIN )
GO



update ConsolidatedClaim set Status = null, LastUpdatedDate = null 
where TPAId = '$(TpaId)'
and Id in ( 
			select Id from ConsolidatedClaim cc
			where cc.TPAId = '$(TpaId)'
			and cc.Status in ('INVGRP', 'NOSUBSTANT')
			and exists ( select 1 from Eligibility e 
						where e.TPAId = '$(TpaId)'
						and e.FilterType = 'Substantiation' 
						and e.EIN = cc.EIN
						and e.SubscriberSSN = cc.ParticipantSSN
						and (e.BenefitEffectiveDate <= cc.ServiceFrom and e.GracePeriodEndDate >= cc.ServiceFrom)
					   )
			)		   
GO


-- Between PRIOR and CURRENT

delete e1 from Eligibility e1  
where e1.TPAId ='HQYV5'
and e1.FilterType = 'SUBSTANTIATION' 
and e1.StatusIndicator = 'LATEST'
and e1.UserDefined4 = 'PRIOR'
and exists (select 1 from Eligibility e2   --but has a terminated CURRENT coverage for the same member acount id and OCS
			where e2.TPAId = e1.TPAId 
			and e2.FilterType = e1.FilterType 
			and e2.StatusIndicator = e1.StatusIndicator   --LATEST
			and e2.UserDefined4 = 'CURRENT'
			and e2.EIN = e1.EIN 
			and e2.SubscriberSSN = e1.SubscriberSSN 
			and cast(e2.UserDefined5 as int) > cast(e1.UserDefined5 as int)   -- different record 
			and e2.UserDefined1 = e1.UserDefined1  -- same member acount id
			and e2.UserDefined2 = e1.UserDefined2  -- same OCS
			and e2.BenefitEffectiveDate = e1.BenefitEffectiveDate -- same PCS & CCS
			)  



	




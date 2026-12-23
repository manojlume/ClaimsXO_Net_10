--  modified term date (second cov term date is not 03/15)
-- 16216731, 5235155									
									
									delete e1 from Eligibility e1 
									where e1.TPAId ='HQYV5'
									and e1.FilterType = 'SUBSTANTIATION' 
									and e1.StatusIndicator = 'LATEST'
									and e1.UserDefined4 = 'CURRENT'
									and exists (select 1 from Eligibility e2   --but has a terminated CURRENT coverage for the same member acount id and OCS
												where e2.TPAId = e1.TPAId 
												and e2.FilterType = e1.FilterType 
												and e2.StatusIndicator = e1.StatusIndicator   --LATEST
												and e2.UserDefined4 = e1.UserDefined4  --CURRENT
												and e2.EIN = e1.EIN 
												and e2.SubscriberSSN = e1.SubscriberSSN 
												--and e2.Id = e1.Id  -- different record --TODO: which check should we use?
												and cast(e2.UserDefined5 as int) > cast(e1.UserDefined5 as int)   -- different record 
												and e2.UserDefined1 = e1.UserDefined1  -- same member acount id
												and e2.UserDefined2 = e1.UserDefined2  -- same OCS
												and not (datepart(month, e2.UserDefined3) = 3 and datepart(day, e2.UserDefined3) = 15)   --not considering this since there is a separate delete method for this scenario
												--and e2.GracePeriodEndDate >= e1.BenefitEffectiveDate and e2.GracePeriodEndDate <= e1.GracePeriodEndDate   -- GracePeriodEndDate of inner record falls within Coverage of outer record
												--and e2.BenefitEffectiveDate = e1.BenefitEffectiveDate   --added just for additional confirmation
									) 

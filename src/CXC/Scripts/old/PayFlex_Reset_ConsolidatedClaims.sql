SET QUOTED_IDENTIFIER ON
GO
update ConsolidatedClaim set Status = null, LastUpdatedDate = null 
where Id in ( 
			select Id from ConsolidatedClaim 
			where TPAId ='PayFlex' 
			and CrossoverDate >='20160101'
			and Status in ('INVGRP', 'NOSUBSTANT') 
			and EIN in (select distinct EIN from Eligibility where TPAId = ConsolidatedClaim.TPAId and filtertype ='Substantiation')) 
GO


--EIN check is not reqiuired as EIN for all records is ALLEIN

SET QUOTED_IDENTIFIER ON
GO

update Claim set Processed =null, ProcessedDate=null
where ID in(
			select ID from claim
			where CrossOverDate >= dateadd(m,-15, getdate())
			and ServiceFrom >= dateadd(m,-15, getdate())
			and TPAId='HSAB'
			and Processed in ('INVPART')
			and exists 
				( 
				select 1 from Eligibility e 
				where e.TPAId = Claim.TPAId 
				and e.EIN = Claim.EIN 
				and e.SubscriberSSN = Claim.PayorId 
				)
			)
GO
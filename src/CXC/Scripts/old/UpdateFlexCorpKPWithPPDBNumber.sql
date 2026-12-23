SET QUOTED_IDENTIFIER ON
GO

update Claim set  PlanId='PPDB0131' 
where TPAId='Flexcorp' 
and CarrierId='Kaiser-HH' 
and EIN='00120008'
and Processed is null
GO

--update Claim set  PlanId='PPDB0071' 
--where TPAId='Flexcorp' 
--and CarrierId='Kaiser-HH' 
--and EIN=''
--and Processed is null
--GO
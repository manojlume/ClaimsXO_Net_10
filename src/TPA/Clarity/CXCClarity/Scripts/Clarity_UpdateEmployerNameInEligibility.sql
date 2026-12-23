SET QUOTED_IDENTIFIER ON
GO
 
update Eligibility set EmployerName=(select distinct Name from Client where client.EIN=Eligibility.EIN)
where tpaid='Clarity'
and exists (select 1 from Client where client.EIN=Eligibility.EIN)
GO

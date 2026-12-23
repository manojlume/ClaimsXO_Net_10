
SET QUOTED_IDENTIFIER ON
GO

UPDATE Eligibility set EIN = 
(select distinct EIN from Client where Client.EmployerCode =  Eligibility.EmployerCode ) 
where TPAId='GDI' 
and FilterType='Eligibility' 
and EIN is null 
and exists ( select * from Client where Client.EmployerCode =  Eligibility.EmployerCode ) 
GO
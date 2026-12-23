SET QUOTED_IDENTIFIER ON
GO


update Claim set Processed='HANDLED', ProcessedDate=GetDate()
where TPAId='GDI' and CarrierId='HPHC' 
and GroupId in (
'C46557',
'C52034',
'C58570',
'C32377')
and Processed='INVPLAN';
SET QUOTED_IDENTIFIER ON
GO

update Claim set Processed='HOLD', ProcessedDate=GETDATE() 
where TPAId='GDI' and CarrierId='Tufts' and EIN='17314000' 
and Processed is null
and providerid not in (
'020222150',
'020423799',
'208146980'
)
GO

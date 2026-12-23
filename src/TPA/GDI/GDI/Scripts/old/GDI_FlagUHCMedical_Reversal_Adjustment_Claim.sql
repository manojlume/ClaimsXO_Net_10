SET QUOTED_IDENTIFIER ON
GO
update Claim set Processed='MANAGG' where TPAId='GDI' and CarrierId='UHC' and ServiceType='H' and Processed is null and ReimbursementType in ('R','A') 
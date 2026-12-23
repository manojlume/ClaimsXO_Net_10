SET QUOTED_IDENTIFIER ON
GO
update Claim set PayTheProvider='1' 
		where Processed is null
		and ServiceType!='H'
		and EIN in (
		'043036456',
		'203639247', 
		'041549430',
		'272692871',
		'042662986',
		'203895091',
		'0FQL');
GO

update claim set PayTheProvider='1'
where TPAId='TASC'
and CarrierId='HlthPlus'
and ServiceType ='H'
and ProviderName is not null
and TargetSystem='BPS' and ProcessedDate is null;
GO





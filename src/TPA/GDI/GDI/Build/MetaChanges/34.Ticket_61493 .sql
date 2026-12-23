
---BSNENYMedicalClaim Provider Mapping
update CXCMap set ColumnName='MCTNNAME'  where MapId='BSNENYMedicalClaim' and TableColumnName='ProviderName'
update CXCMap set ColumnName='MCTNADDR1' where MapId='BSNENYMedicalClaim' and TableColumnName='ProviderAddress1'
update CXCMap set ColumnName='MCTNADDR2' where MapId='BSNENYMedicalClaim' and TableColumnName='ProviderAddress2'
update CXCMap set ColumnName='MCTNCITY'  where MapId='BSNENYMedicalClaim' and TableColumnName='ProviderCity'
update CXCMap set ColumnName='MCTNSTATE' where MapId='BSNENYMedicalClaim' and TableColumnName='ProviderState'
update CXCMap set ColumnName='MCTNZIP'   where MapId='BSNENYMedicalClaim' and TableColumnName='ProviderZip'

update CXCMap set TableColumnName='ServiceTo'   where MapId='BSNENYMedicalClaim' and ColumnName='LastServiceDate'


--BSNENY Medical and Pharma Insert lifecycle step
update LifeCycle set CycleState ='INSERT_MEDICAL_CLAIM' where  CycleId='GDIBSNENYMedicalClaim_ClaimIns' and CycleState = 'INSERT_CLAIM'
update LifeCycle set CycleState ='INSERT_PHARMA_CLAIM' where  CycleId='GDIBSNENYPharmaClaim_ClaimIns' and CycleState = 'INSERT_CLAIM'

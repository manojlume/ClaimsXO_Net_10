
-- Update mapping for EyeMed file name pattern.

update LifeCycle set Pattern = 'PROD_*_EyeMed_895452_HSAB_Claims_*.csv'
where TPAId = 'HSAB'
and CarrierId = 'EYEMED'
and CycleId = 'HSABank_EyeMed_Vision_ClaimIns'
and Pattern = 'PROD_OLI411_EyeMed_895452_HSAB_Claims_*.csv'
and CycleStateSeq IN (1, 3)

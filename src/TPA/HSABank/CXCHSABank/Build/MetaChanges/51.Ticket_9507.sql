--update file naming convention for DDL feed

update LifeCycle
set Pattern = 'PROD_*_DDInsCo_201670_HSAB_Claims_*.txt'
where CycleId = 'HSABank_DeltaDental_ClaimIns'
and Pattern = 'PROD_GMR537_DDInsCo_201670_HSAB_Claims_*.txt'
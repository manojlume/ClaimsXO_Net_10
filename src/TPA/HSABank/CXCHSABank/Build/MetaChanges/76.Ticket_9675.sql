-- Update file naming convention for DDMA feed

update LifeCycle
set Pattern = 'PROD_*_DDMA_139388_HSAB_Claims_*.txt'
where CycleId = 'HSABank_DeltaDentalMA_ClaimIns'
and Pattern = 'PROD_*_DDMA_904533_HSAB_Claims_*.txt'

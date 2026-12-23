
-- update the filenaming convention for Medica Claims insert

update LifeCycle
set Pattern = 'PROD_Medica_884758_HSAB_Claims_*.txt'
where CycleId = 'HSABank_Medica_ClaimIns'
and CycleStateSeq IN (1, 3)
and Pattern = 'PROD_Medica_374512_HSAB_Claims_*.txt'
--update file naming convention for OptIn file

update LifeCycle
set Pattern = 'HSAB_202162_STDELIG_*.csv'
where CycleId = 'HSABank_EligibilityFilterIns'
and Pattern = 'HSAB_999998_STDELIG_*.csv'
-- update file extension for claims import file

update LifeCycle
set Pattern = 'elevate_*.csv'
where TPAId = 'Elevate'
and CycleId = 'Elevate_ClaimGen'
and Pattern = 'elevate_*.ext'


update LifeCycle
set Pattern = 'Elevate_REPROCESS_*.csv'
where TPAId = 'Elevate'
and CycleId = 'Elevate_RClaimGen'
and Pattern = 'Elevate_REPROCESS_*.ext'
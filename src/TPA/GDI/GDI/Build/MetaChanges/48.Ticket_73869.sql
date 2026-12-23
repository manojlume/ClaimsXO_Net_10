
-- setting serviceType to Null 
update LifeCycle
set ServiceType = NULL
where CycleId = 'GDIAetnaWeeklyStdMedical_ClaimIns'
and CycleState = 'INSERT_STD_MEDICAL_CLAIM'
and CycleStateSeq = 2
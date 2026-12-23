UPDATE LifeCycle 
SET ServiceType = NULL
WHERE CycleId = 'HSABank_Horizon_BCBSNJ_Medical_ClaimIns'
  AND CycleStateSeq=2
  AND CycleState = 'INSERT_CLAIM'
  AND ServiceType = 'H';
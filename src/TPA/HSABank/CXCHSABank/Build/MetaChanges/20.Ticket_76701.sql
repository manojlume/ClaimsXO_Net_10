--Update lifecycle state for DeltaDentalVA claim insert
update LifeCycle
set CycleState = 'INSERT_DENTAL_CLAIM'
where CycleId = 'HSABank_DeltaDentalVA_ClaimIns'
and CycleState = 'INSERT_CLAIM'
and CycleStateSeq = 2
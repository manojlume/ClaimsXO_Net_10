
update LifeCycle set CycleStateSeq=3
where CycleStateSeq=2
and CycleId='GDI_ClaimProc'
and CycleState='Validate_Claim'

update LifeCycle set CycleStateSeq=4
where CycleStateSeq=3
and CycleId='GDI_ClaimProc'
and CycleState='Update_HPPharmaClaim'

update LifeCycle set CycleStateSeq=5
where CycleStateSeq=4
and CycleId='GDI_ClaimProc'
and CycleState='UPDATE_POSTVALIDATE'

update LifeCycle set CycleStateSeq=2
where CycleStateSeq=5
and CycleId='GDI_ClaimProc'
and CycleState='CHECK_EXPENSECOVERAGE'
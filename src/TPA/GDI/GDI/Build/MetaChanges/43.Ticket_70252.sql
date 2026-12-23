
-- GDI Post Claim Insert Process
delete from lifecycle where CycleId='GDI_ClaimProc' and CycleState='Update_PreValidateClaim'
update lifecycle set CycleStateSeq= CycleStateSeq - 1 where CycleId='GDI_ClaimProc'

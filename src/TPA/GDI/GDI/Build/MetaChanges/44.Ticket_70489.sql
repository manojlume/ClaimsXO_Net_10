
update lifecycle set Pattern = 'GDI_HNE_*_P_*.txt' where CycleId = 'HNE_ClaimIns' and CycleState='PULL' and Pattern = 'GDI_HNE_CLAIM_P_*.txt'
update lifecycle set Pattern = 'GDI_HNE_*_P_*.txt' where CycleId = 'HNE_ClaimIns' and CycleState='CLAIMARCH' and Pattern = 'GDI_HNE_CLAIM_P_*.txt'

 
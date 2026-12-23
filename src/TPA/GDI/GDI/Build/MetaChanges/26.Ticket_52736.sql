update LifeCycle set Pattern = 'GDI_BSNENY_*_Rx_Claim-en_*.csv' where cycleid = 'GDIBSNENYPharmaClaim_ClaimIns' and CycleState = 'PULL'
update LifeCycle set Pattern = 'GDI_BSNENY_*_Rx_Claim-en_*.csv' where cycleid = 'GDIBSNENYPharmaClaim_ClaimIns' and CycleState = 'CLAIMARCH'

update LifeCycle set Pattern = 'GDI_BSNENY_*_Med_Claim-en_*.csv' where cycleid = 'GDIBSNENYMedicalClaim_ClaimIns' and CycleState = 'PULL'
update LifeCycle set Pattern = 'GDI_BSNENY_*_Med_Claim-en_*.csv' where cycleid = 'GDIBSNENYMedicalClaim_ClaimIns' and CycleState = 'CLAIMARCH'

update LifeCycle set Pattern='AHP_GDYN_Weekly_BH_*.csv' where TPAId='GDI' and CycleId='AllwaysBehavioralHealth_ClaimIns' and CycleState='PULL'
update LifeCycle set Pattern='AHP_GDYN_Weekly_BH_*.csv' where TPAId='GDI' and CycleId='AllwaysBehavioralHealth_ClaimIns' and CycleState='CLAIMARCH'

update LifeCycle set Pattern='AHP_GDYN_Weekly_RX_*.csv' where TPAId='GDI' and CycleId='AllwaysPharma_ClaimIns' and CycleState='PULL'
update LifeCycle set Pattern='AHP_GDYN_Weekly_RX_*.csv' where TPAId='GDI' and CycleId='AllwaysPharma_ClaimIns' and CycleState='CLAIMARCH'

update LifeCycle set Pattern='AHP_GDYN_Weekly_prvclm_*.csv' where TPAId='GDI' and CycleId='AllwaysMedical_ClaimIns' and CycleState='PULL'
update LifeCycle set Pattern='AHP_GDYN_Weekly_prvclm_*.csv' where TPAId='GDI' and CycleId='AllwaysMedical_ClaimIns' and CycleState='CLAIMARCH'

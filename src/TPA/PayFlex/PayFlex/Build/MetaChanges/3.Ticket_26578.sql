
Update [LifeCycle] set [Pattern] = 'PF_PayFlex_*_BCBSROCH*.psv' where CycleId = 'PayFlexBCBSROCH_ClaimIns' and CycleState = 'PULL' and  CycleStateSeq ='1'
Update [LifeCycle] set [Pattern] = 'PF_PayFlex_*_BCBSROCH*.psv' where CycleId = 'PayFlexBCBSROCH_ClaimIns' and CycleState = 'ARCHIVE' and CycleStateSeq ='3'
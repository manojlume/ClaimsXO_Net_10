update lifecycle set pattern = 'PF_PayFlex_*_DELDEN.psv' where cycleid = 'PayFlexDeltaDental_ClaimIns' and pattern = 'PF_PayFlex_*_Delta*.psv'
update LifeCycle set CycleEntryPoint = 'ftp\PayFlex\tocxc\claims\DELDEN' where cycleid = 'PayFlexDeltaDental_ClaimIns' and CarrierId = 'DELDEN' and CycleStateSeq = '1'

update LifeCycle set CycleId = 'PayFlexDELDEN_ClaimIns' where CycleId = 'PayFlexDeltaDental_ClaimIns'

update FileLifeCycle set FileTypeId = 'PayFlexDELDEN_ClaimIns', CycleId = 'PayFlexDELDEN_ClaimIns' where CycleId = 'PayFlexDeltaDental_ClaimIns'
update FileTypeMaster set FileTypeId = 'PayFlexDELDEN_ClaimIns', FileTypeName = 'PayFlexDELDEN_ClaimIns' where FileTypeId = 'PayFlexDeltaDental_ClaimIns'
update schedule set ScheduleId = 'PayFlexDELDEN_ClaimIns', FileTypeId = 'PayFlexDELDEN_ClaimIns' where ScheduleId = 'PayFlexDeltaDental_ClaimIns'

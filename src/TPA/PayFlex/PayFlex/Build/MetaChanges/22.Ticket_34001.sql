update LifeCycle set Pattern = 'PF_PayFlex_*_EXPRESS.psv', CycleEntryPoint = 'ftp\PayFlex\tocxc\claims\EXPRESS' where cycleid = 'PayFlexExpressScripts_ClaimIns' and CarrierId = 'EXPRESS' and CycleStateSeq = '1'
update LifeCycle set Pattern = 'PF_PayFlex_*_EXPRESS.psv' where cycleid = 'PayFlexExpressScripts_ClaimIns' and CarrierId = 'EXPRESS' and CycleStateSeq = '3'

update LifeCycle set CycleId = 'PayFlexEXPRESS_ClaimIns' where CycleId = 'PayFlexExpressScripts_ClaimIns'

update FileLifeCycle set FileTypeId = 'PayFlexEXPRESS_ClaimIns', CycleId = 'PayFlexEXPRESS_ClaimIns' where CycleId = 'PayFlexExpressScripts_ClaimIns'
update FileTypeMaster set FileTypeId = 'PayFlexEXPRESS_ClaimIns', FileTypeName = 'PayFlexEXPRESS_ClaimIns' where FileTypeId = 'PayFlexExpressScripts_ClaimIns'
update schedule set ScheduleId = 'PayFlexEXPRESS_ClaimIns', FileTypeId = 'PayFlexEXPRESS_ClaimIns' where ScheduleId = 'PayFlexExpressScripts_ClaimIns'

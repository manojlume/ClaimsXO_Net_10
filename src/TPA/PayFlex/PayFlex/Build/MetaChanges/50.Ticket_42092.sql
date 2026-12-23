delete from FileTypeMaster where FileTypeId = 'PayFlexOptium_ClaimIns'
delete from schedule where ScheduleId = 'PayFlexOptium_ClaimIns'
delete from LifeCycle where CycleId = 'PayFlexOptium_ClaimIns'
delete from FileLifeCycle where FileTypeId = 'PayFlexOptium_ClaimIns'

delete from LifeCycle where CycleId = 'PayFlex_CheckDuplicateClaim' and CycleStateSeq = '19' and CarrierId = 'OPTIUM'
update LifeCycle set CycleStateSeq = CycleStateSeq - 1 where CycleId = 'PayFlex_CheckDuplicateClaim' and CycleStateSeq > 19 


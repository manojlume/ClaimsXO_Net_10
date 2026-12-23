update FileLifeCycle set CycleId = FileTypeId where FileTypeId = 'PayFlexDELTADENTALMN_ClaimIns'
update FileTypeMaster set FileTypeName = FileTypeId where FileTypeId = 'PayFlexDELTADENTALMN_ClaimIns'
update Schedule set FileTypeId = ScheduleId where ScheduleId = 'PayFlexDELTADENTALMN_ClaimIns'
update LifeCycle set CycleName = CycleId where CycleId = 'PayFlexDELTADENTALMN_ClaimIns'

update FileLifeCycle set CycleId = FileTypeId where FileTypeId = 'PayFlexDELTADENTALMA_ClaimIns'
update FileTypeMaster set FileTypeName = FileTypeId where FileTypeId = 'PayFlexDELTADENTALMA_ClaimIns'
update Schedule set FileTypeId = ScheduleId where ScheduleId = 'PayFlexDELTADENTALMA_ClaimIns'
update LifeCycle set CycleName = CycleId where CycleId = 'PayFlexDELTADENTALMA_ClaimIns'

update LifeCycle set CycleName = CycleId where cycleid = 'PayFlexDELDEN_ClaimIns'
update LifeCycle set CycleName = CycleId where cycleid = 'PayFlexEXPRESS_ClaimIns'

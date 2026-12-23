update FileTypeMaster set FileTypeId = 'ClarityTPAStream_ClaimIns', FileTypeName = 'ClarityTPAStream_ClaimIns' where FileTypeId = 'Clarity_ClaimIns'
update LifeCycle set CycleId = 'ClarityTPAStream_ClaimIns', CycleName = 'ClarityTPAStream_ClaimIns' where CycleId = 'Clarity_ClaimIns'
update FileLifeCycle set FileTypeId = 'ClarityTPAStream_ClaimIns', CycleId = 'ClarityTPAStream_ClaimIns' where FileTypeId = 'Clarity_ClaimIns'

update lifecycle set CycleEntryPoint = 'ftp\Clarity\tocxc\claims\TPAStream' where CycleId = 'ClarityTPAStream_ClaimIns' and CycleState = 'PULL' 
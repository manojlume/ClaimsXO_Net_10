
------ HCSC-CC Lifecycle updates

update FileTypeMaster set filetypeid = 'PayFlexHCSCCC_ClaimIns', FileTypeName = 'PayFlexHCSCCC_ClaimIns', [Owner] = 'HCSCCC' where filetypeid = 'PayFlexHCSC_ClaimIns'

update schedule set ScheduleId = 'PayFlexHCSCCC_ClaimIns', FileTypeId = 'PayFlexHCSCCC_ClaimIns' where ScheduleId = 'PayFlexHCSC_ClaimIns'

update LifeCycle set CycleId = 'PayFlexHCSCCC_ClaimIns', CycleName = 'PayFlexHCSCCC_ClaimIns', CarrierId = 'HCSCCC' where CycleId = 'PayFlexHCSC_ClaimIns'

update FileLifeCycle set filetypeid = 'PayFlexHCSCCC_ClaimIns', CycleId = 'PayFlexHCSCCC_ClaimIns' where filetypeid = 'PayFlexHCSC_ClaimIns'

update LifeCycle set CarrierId = 'HCSCCC' where CycleId = 'PayFlex_CheckDuplicateClaim' and CycleStateSeq = '2'

update LifeCycle set CycleEntryPoint = 'ftp\PayFlex\toCXC\claims\HCSCCC' where CycleId = 'PayFlexHCSCCC_ClaimIns' and CycleStateSeq = '1' 



------ HCSC Lifecycle 
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlexHCSC_ClaimIns', 'PayFlexHCSC_ClaimIns', 'HCSC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlexHCSC_ClaimIns','PayFlexHCSC_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6'); 


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexHCSC_ClaimIns', 'PayFlexHCSC_ClaimIns', 'PULL', 1, 'ftp\PayFlex\tocxc\claims\HCSC', 'staging\PayFlex\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_HCSC.psv', null, 'PayFlex', 'HCSC', null); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexHCSC_ClaimIns', 'PayFlexHCSC_ClaimIns', 'INSERT_CLAIM', 2, 'staging\PayFlex\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'PayFlexCarrier_ClaimRecord_schema.xml', 'PayFlex', 'HCSC', 'PayFlexCarrierClaimInsert'); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexHCSC_ClaimIns', 'PayFlexHCSC_ClaimIns', 'ARCHIVE', 3, 'staging\PayFlex\in\claims', 'archive\PayFlex\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_HCSC.psv', null, 'PayFlex', 'HCSC', null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess) 
Values ('PayFlexHCSC_ClaimIns','PayFlexHCSC_ClaimIns','Y','Y'); 



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 107, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'HCSC', null, null); 


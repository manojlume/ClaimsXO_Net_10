
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlexDELTADENTALPA_ClaimIns', 'PayFlexDELTADENTALPA_ClaimIns', 'DELTADENTALPA', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlexDELTADENTALPA_ClaimIns','PayFlexDELTADENTALPA_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6'); 


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALPA_ClaimIns', 'PayFlexDELTADENTALPA_ClaimIns', 'PULL', 1, 'ftp\PayFlex\tocxc\claims\DELTADENTALPA', 'staging\PayFlex\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_DeltaDental-PA.psv', null, 'PayFlex', 'DELTADENTALPA', null); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALPA_ClaimIns', 'PayFlexDELTADENTALPA_ClaimIns', 'INSERT_CLAIM', 2, 'staging\PayFlex\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'PayFlexCarrier_ClaimRecord_schema.xml', 'PayFlex', 'DELTADENTALPA', 'PayFlexCarrierClaimInsert'); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALPA_ClaimIns', 'PayFlexDELTADENTALPA_ClaimIns', 'ARCHIVE', 3, 'staging\PayFlex\in\claims', 'archive\PayFlex\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_DeltaDental-PA.psv', null, 'PayFlex', 'DELTADENTALPA', null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess) 
Values ('PayFlexDELTADENTALPA_ClaimIns','PayFlexDELTADENTALPA_ClaimIns','Y','Y'); 



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 109, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'DELTADENTALPA', null, null); 



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlexDELTADENTALNE_ClaimIns', 'PayFlexDELTADENTALNE_ClaimIns', 'DELTADENTALNE', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlexDELTADENTALNE_ClaimIns','PayFlexDELTADENTALNE_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6'); 


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALNE_ClaimIns', 'PayFlexDELTADENTALNE_ClaimIns', 'PULL', 1, 'ftp\PayFlex\tocxc\claims\DELTADENTALNE', 'staging\PayFlex\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_DELTADENTAL-NE.psv', null, 'PayFlex', 'DELTADENTALNE', null); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALNE_ClaimIns', 'PayFlexDELTADENTALNE_ClaimIns', 'INSERT_CLAIM', 2, 'staging\PayFlex\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'PayFlexCarrier_ClaimRecord_schema.xml', 'PayFlex', 'DELTADENTALNE', 'PayFlexCarrierClaimInsert'); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALNE_ClaimIns', 'PayFlexDELTADENTALNE_ClaimIns', 'ARCHIVE', 3, 'staging\PayFlex\in\claims', 'archive\PayFlex\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_DELTADENTAL-NE.psv', null, 'PayFlex', 'DELTADENTALNE', null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess) 
Values ('PayFlexDELTADENTALNE_ClaimIns','PayFlexDELTADENTALNE_ClaimIns','Y','Y'); 



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 110, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'DELTADENTALNE', null, null); 



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlexDELTADENTALTX_ClaimIns', 'PayFlexDELTADENTALTX_ClaimIns', 'DELTADENTALTX', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlexDELTADENTALTX_ClaimIns','PayFlexDELTADENTALTX_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6'); 


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALTX_ClaimIns', 'PayFlexDELTADENTALTX_ClaimIns', 'PULL', 1, 'ftp\PayFlex\tocxc\claims\DELTADENTALTX', 'staging\PayFlex\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_DELTADENTAL-TX.psv', null, 'PayFlex', 'DELTADENTALTX', null); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALTX_ClaimIns', 'PayFlexDELTADENTALTX_ClaimIns', 'INSERT_CLAIM', 2, 'staging\PayFlex\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'PayFlexCarrier_ClaimRecord_schema.xml', 'PayFlex', 'DELTADENTALTX', 'PayFlexCarrierClaimInsert'); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALTX_ClaimIns', 'PayFlexDELTADENTALTX_ClaimIns', 'ARCHIVE', 3, 'staging\PayFlex\in\claims', 'archive\PayFlex\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_DELTADENTAL-TX.psv', null, 'PayFlex', 'DELTADENTALTX', null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess) 
Values ('PayFlexDELTADENTALTX_ClaimIns','PayFlexDELTADENTALTX_ClaimIns','Y','Y'); 



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 111, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'DELTADENTALTX', null, null); 



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlexDELTADENTALCA_ClaimIns', 'PayFlexDELTADENTALCA_ClaimIns', 'DELTADENTALCA', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlexDELTADENTALCA_ClaimIns','PayFlexDELTADENTALCA_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6'); 


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALCA_ClaimIns', 'PayFlexDELTADENTALCA_ClaimIns', 'PULL', 1, 'ftp\PayFlex\tocxc\claims\DELTADENTALCA', 'staging\PayFlex\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_DELTADENTAL-CA.psv', null, 'PayFlex', 'DELTADENTALCA', null); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALCA_ClaimIns', 'PayFlexDELTADENTALCA_ClaimIns', 'INSERT_CLAIM', 2, 'staging\PayFlex\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'PayFlexCarrier_ClaimRecord_schema.xml', 'PayFlex', 'DELTADENTALCA', 'PayFlexCarrierClaimInsert'); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALCA_ClaimIns', 'PayFlexDELTADENTALCA_ClaimIns', 'ARCHIVE', 3, 'staging\PayFlex\in\claims', 'archive\PayFlex\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_DELTADENTAL-CA.psv', null, 'PayFlex', 'DELTADENTALCA', null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess) 
Values ('PayFlexDELTADENTALCA_ClaimIns','PayFlexDELTADENTALCA_ClaimIns','Y','Y'); 



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 112, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'DELTADENTALCA', null, null); 




update LifeCycle set CycleEntryPoint = 'ftp\PayFlex\tocxc\claims\DELTADENTALGA', CarrierId = 'DELTADENTALGA' where CycleId = 'PayFlexDELTADENGA_ClaimIns' and CycleEntryPoint = 'ftp\PayFlex\tocxc\claims\DELTADENGA' 
update LifeCycle set CycleEntryPoint = 'ftp\PayFlex\tocxc\claims\DELTADENTALMA', CarrierId = 'DELTADENTALMA' where CycleId = 'PayFlexDELTADENMA_ClaimIns' and CycleEntryPoint = 'ftp\PayFlex\tocxc\claims\DELTADENMA' 
update LifeCycle set CycleEntryPoint = 'ftp\PayFlex\tocxc\claims\DELTADENTALMN', CarrierId = 'DELTADENTALMN' where CycleId = 'PayFlexDELTADENMN_ClaimIns' and CycleEntryPoint = 'ftp\PayFlex\tocxc\claims\DELTADENMN' 

update LifeCycle set CycleId = 'PayFlexDELTADENTALGA_ClaimIns', CycleName = 'PayFlexDELTADENTALGA_ClaimIns', CarrierId = 'DELTADENTALGA' where CycleId = 'PayFlexDELTADENGA_ClaimIns'
update FileTypeMaster set FileTypeId = 'PayFlexDELTADENTALGA_ClaimIns', FileTypeName = 'PayFlexDELTADENTALGA_ClaimIns', [Owner] = 'DELTADENTALGA' where FileTypeId = 'PayFlexDELTADENGA_ClaimIns'
update schedule set ScheduleId = 'PayFlexDELTADENTALGA_ClaimIns', FileTypeId = 'PayFlexDELTADENTALGA_ClaimIns' where ScheduleId = 'PayFlexDELTADENGA_ClaimIns'
update FileLifeCycle set FileTypeId = 'PayFlexDELTADENTALGA_ClaimIns', CycleId = 'PayFlexDELTADENTALGA_ClaimIns' where FileTypeId = 'PayFlexDELTADENGA_ClaimIns'

update LifeCycle set CycleId = 'PayFlexDELTADENTALMA_ClaimIns', CycleName = 'PayFlexDELTADENTALGA_ClaimIns', CarrierId = 'DELTADENTALMA' where CycleId = 'PayFlexDELTADENMA_ClaimIns'
update FileTypeMaster set FileTypeId = 'PayFlexDELTADENTALMA_ClaimIns', FileTypeName = 'PayFlexDELTADENTALGA_ClaimIns', [Owner] = 'DELTADENTALMA' where FileTypeId = 'PayFlexDELTADENMA_ClaimIns'
update schedule set ScheduleId = 'PayFlexDELTADENTALMA_ClaimIns', FileTypeId = 'PayFlexDELTADENTALGA_ClaimIns' where ScheduleId = 'PayFlexDELTADENMA_ClaimIns'
update FileLifeCycle set FileTypeId = 'PayFlexDELTADENTALMA_ClaimIns', CycleId = 'PayFlexDELTADENTALGA_ClaimIns' where FileTypeId = 'PayFlexDELTADENMA_ClaimIns'

update LifeCycle set CycleId = 'PayFlexDELTADENTALMN_ClaimIns', CycleName = 'PayFlexDELTADENTALGA_ClaimIns', CarrierId = 'DELTADENTALMN' where CycleId = 'PayFlexDELTADENMN_ClaimIns'
update FileTypeMaster set FileTypeId = 'PayFlexDELTADENTALMN_ClaimIns', FileTypeName = 'PayFlexDELTADENTALGA_ClaimIns', [Owner] = 'DELTADENTALMN' where FileTypeId = 'PayFlexDELTADENMN_ClaimIns'
update schedule set ScheduleId = 'PayFlexDELTADENTALMN_ClaimIns', FileTypeId = 'PayFlexDELTADENTALGA_ClaimIns' where ScheduleId = 'PayFlexDELTADENMN_ClaimIns'
update FileLifeCycle set FileTypeId = 'PayFlexDELTADENTALMN_ClaimIns', CycleId = 'PayFlexDELTADENTALGA_ClaimIns' where FileTypeId = 'PayFlexDELTADENMN_ClaimIns'


update LifeCycle set CarrierId = 'DELTADENTALGA' where CycleId = 'PayFlex_CheckDuplicateClaim' and CycleStateSeq = 49
update LifeCycle set CarrierId = 'DELTADENTALMA' where CycleId = 'PayFlex_CheckDuplicateClaim' and CycleStateSeq = 48
update LifeCycle set CarrierId = 'DELTADENTALMN' where CycleId = 'PayFlex_CheckDuplicateClaim' and CycleStateSeq = 47





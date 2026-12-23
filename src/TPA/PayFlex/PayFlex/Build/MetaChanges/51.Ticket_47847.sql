
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('PayFlexDELTADENTALTN_ClaimIns', 'PayFlexDELTADENTALTN_ClaimIns', 'DELTADENTALTN', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('PayFlexDELTADENTALTN_ClaimIns','PayFlexDELTADENTALTN_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6'); 


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALTN_ClaimIns', 'PayFlexDELTADENTALTN_ClaimIns', 'PULL', 1, 'ftp\PayFlex\tocxc\claims\DELTADENTALTN', 'staging\PayFlex\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_DeltaDental-TN.psv', null, 'PayFlex', 'DELTADENTALTN', null); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALTN_ClaimIns', 'PayFlexDELTADENTALTN_ClaimIns', 'INSERT_CLAIM', 2, 'staging\PayFlex\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'PayFlexCarrier_ClaimRecord_schema.xml', 'PayFlex', 'DELTADENTALTN', 'PayFlexCarrierClaimInsert'); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('PayFlexDELTADENTALTN_ClaimIns', 'PayFlexDELTADENTALTN_ClaimIns', 'ARCHIVE', 3, 'staging\PayFlex\in\claims', 'archive\PayFlex\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PF_PayFlex_*_DeltaDental-TN.psv', null, 'PayFlex', 'DELTADENTALTN', null); 

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess) 
Values ('PayFlexDELTADENTALTN_ClaimIns','PayFlexDELTADENTALTN_ClaimIns','Y','Y'); 



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('PayFlex_CheckDuplicateClaim', 'PayFlex_CheckDuplicateClaim', 'CHECK_DUPLICATE_CLAIM', 113, null, NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'PayFlex', 'DELTADENTALTN', null, null); 



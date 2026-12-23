
-- replace monitor for AnthemMCULIT with AnthemSG
update Monitor set CarrierId='AnthemWithSG'  where tpaid='GDI' and CarrierId = 'AnthemMCULIT'


--remove AnthemMCULIT Claim Insert
delete from FileTypeMaster where FileTypeId='GDIAnthemMCULIT_ClaimIns'
delete from Schedule where FileTypeId='GDIAnthemMCULIT_ClaimIns'
delete from LifeCycle where CycleId='GDIAnthemMCULIT_ClaimIns'
delete from FileLifeCycle where FileTypeId='GDIAnthemMCULIT_ClaimIns'


--add Anthem With SubGroups Claim Insert
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('GDIAnthemWithSG_ClaimIns', 'GDIAnthemWithSG_ClaimIns', 'AnthemWithSG', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('GDIAnthemWithSG_ClaimIns','GDIAnthemWithSG_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIAnthemWithSG_ClaimIns', 'GDIAnthemWithSG_ClaimIns', 'PULL', 1, 'ftp\GDI\tocxc\claims\AnthemWithSG', 'staging\GDI\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GRP*.csv', null, 'GDI', 'AnthemWithSG', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIAnthemWithSG_ClaimIns', 'GDIAnthemWithSG_ClaimIns', 'INSERT_CLAIM', 2, 'staging\GDI\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Anthem_schema.xml', 'GDI', 'AnthemWithSG', 'AnthemClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('GDIAnthemWithSG_ClaimIns', 'GDIAnthemWithSG_ClaimIns', 'CLAIMARCH', 3, 'staging\GDI\in\claims', 'archive\GDI\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'GRP*.csv', null, 'GDI', 'AnthemWithSG', null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('GDIAnthemWithSG_ClaimIns','GDIAnthemWithSG_ClaimIns','Y','Y');
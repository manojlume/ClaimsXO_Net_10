
-- Insert Clarity Carriers Claim.

insert into CXCMapMaster (MapId, TableName, MapType) Values('ClarityCarrierClaim','Claim','ClarityCarrierClaim');


insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityCarrierClaim','EIN','AlegeusEmployerId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityCarrierClaim','PayorId','AlegeusEmployeeId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityCarrierClaim','ServiceFrom','ServiceStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityCarrierClaim','ServiceTo','ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityCarrierClaim','Copay','CopayTotal');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityCarrierClaim','Deductible','DeductibleTotal');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityCarrierClaim','CoIns','CoinsuranceTotal');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ClarityCarrierClaim','TotalPatientLiability','SubscriberResponsibility');


 -- Clarity ClaimIns Lifecycle
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Clarity_ClaimIns', 'Clarity_ClaimIns', 'Clarity', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL); 

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Clarity_ClaimIns', 'Clarity_ClaimIns', 'PULL', 1, 'ftp\Clarity\tocxc\claims', 'staging\Clarity\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, '*.csv', null, 'Clarity', 'TPAStream', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('Clarity_ClaimIns', 'Clarity_ClaimIns', 'INSERT_CLAIM', 2, 'staging\Clarity\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Clarity_CarrierClaim_schema.xml', 'Clarity', 'TPAStream', 'ClarityCarrierClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Clarity_ClaimIns', 'Clarity_ClaimIns', 'ARCHIVE', 3, 'staging\Clarity\in\claims', 'archive\Clarity\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, '*.csv', null, 'Clarity', 'TPAStream', null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Clarity_ClaimIns','Clarity_ClaimIns','Y','Y');



-- Insert Consolidate claim.
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Clarity_Consolidated_ClaimIns', 'Clarity_Consolidated_ClaimIns', 'Clarity', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
VALUES ('Clarity_Consolidated_ClaimIns','Clarity_Consolidated_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Clarity_Consolidated_ClaimIns', 'Clarity_Consolidated_ClaimIns', 'CONSOLIDATE_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'Clarity', null, null);

INSERT into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Clarity_Consolidated_ClaimIns','Clarity_Consolidated_ClaimIns','Y','Y');


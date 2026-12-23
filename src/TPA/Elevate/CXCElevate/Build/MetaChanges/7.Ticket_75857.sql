

-- Elevate Manual Claim Gen

INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType]) VALUES (N'ElevateManualClaimGen', N'Claim', N'ElevateManualClaimGen');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'Processed','Reason');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'EIN','EIN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'ServiceType','Channel');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'EmployeeFirstName','EmployeeFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'EmployeeLastName','EmployeeLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'PayorId','EmployeeSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'PatientFirstName', 'PatientFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'PatientLastName', 'PatientLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'PatientSSN','PatientSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'ClaimNumber','ClaimNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'ClaimRecordNum','ServiceLineNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'AdjustmentType','AdjustmentNumber');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'ReimbursementType','ReimbursementType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'ServiceFrom', 'ServiceFromDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'ServiceTo', 'ServiceEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'Copay', 'Copay');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'Deductible', 'Deductible');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'Coins', 'Coins');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'ProviderName', 'ProviderName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'CrossoverDate', 'CrossoverDate'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'XOFileName', 'FileName'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'CarrierId','Carrier');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'Id', 'CXCId'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateManualClaimGen', 'PayTheProvider', 'PayTheProvider');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_ManualClaimGen', 'Elevate_ManualClaimGen', 'Elevate', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_ManualClaimGen','Elevate_ManualClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('Elevate_ManualClaimGen', 'Elevate_ManualClaimGen', 'GEN_MANUALCLAIM', 1, NULL, 'staging\Elevate\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'ElevateManualClaim_schema.xml', 'Elevate', null, 'ElevateManualClaimGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('Elevate_ManualClaimGen', 'Elevate_ManualClaimGen', 'Push_Claim', 2, 'staging\Elevate\out\claims', 'ftp\Elevate\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Elevate_MANUAL_*.csv', null,'Elevate', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('Elevate_ManualClaimGen', 'Elevate_ManualClaimGen', 'CLAIMARCH', 3, 'staging\Elevate\out\claims', 'archive\Elevate\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Elevate_MANUAL_*.csv', null, 'Elevate', null, null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_ManualClaimGen','Elevate_ManualClaimGen','Y','Y');


-- Processed flags

insert into Flag values('INVPLAN', 'Manual', 'Elevate', 'Employer not in Control file', 'Claim');
insert into Flag values('NOPART', 'Manual', 'Elevate', 'Participant SSN is missing in Claim', 'Claim');
insert into Flag values('INVPART', 'Manual', 'Elevate', 'Participant SSN in Claim is missing in Eligibility', 'Claim');
insert into Flag values('INVLH1CODE', 'Manual', 'Elevate', 'Participant SSN in Claim is not associated with the correct TPA Employer Code in Eligibility', 'Claim');
insert into Flag values('SDF', 'Manual', 'Elevate', 'Service Date does not fall within Coverage Period', 'Claim');

insert into CXCMapMaster (MapId, TableName, MapType) Values('HighMarkPharma','Claim','HighMarkPharma');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','AdjustmentType','Process_Status_Code');  
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','AmtCharged','Provider_Charge_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','AmtPaid','Payment');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','ClaimNumber','Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','CoIns','CoInsurance');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','EIN','Client_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','EmployeeFirstName','Contract_Holder_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','EmployeeLastName','Contract_Holder_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','GroupId','Group_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','PatientFirstName','Patient_First_Name'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','PatientDOB','Patient_Birthdate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','PatientLastName','Patient_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','PayorId','Employee_Agreement_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','ProviderName','Provider_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','ReimbursementDate','Finalization_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','ServiceFrom','From_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','ServiceTypeCode','Claim_Type');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkPharma','UserDefined1','Carrier_Number');



INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HighMarkPharma_ClaimIns', 'HighMarkPharma_ClaimIns', 'HighMark', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HighMarkPharma_ClaimIns','HighMarkPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HighMarkPharma_ClaimIns', 'HighMarkPharma_ClaimIns', 'PULL', 1, 'ftp\PrimePay\tocxc\claims\HIGHMARK', 'staging\PrimePay\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Highmark_PP_RX_*.txt', null, 'PrimePay', 'HighMark', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HighMarkPharma_ClaimIns', 'HighMarkPharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\PrimePay\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HighMark_Pharma_schema.xml', 'PrimePay', 'HighMark', 'HighMarkPharma','P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HighMarkPharma_ClaimIns', 'HighMarkPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\PrimePay\in\claims', 'archive\PrimePay\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Highmark_PP_RX_*.txt', null, 'PrimePay', 'HighMark', null);
 
Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HighMarkPharma_ClaimIns','HighMarkPharma_ClaimIns','Y','Y');


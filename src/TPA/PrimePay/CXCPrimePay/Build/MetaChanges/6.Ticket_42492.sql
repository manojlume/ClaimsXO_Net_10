
insert into CXCMapMaster (MapId, TableName, MapType) Values('HighMarkMedicalClaim','Claim','HighMarkMedicalClaim');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','AdjustmentType','Process_Status_Code');  
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','AmtAllowed','Allowed_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','AmtCharged','Total_Submitted_Charges');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','AmtPaid','Payment');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','ClaimNumber','Claim_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','ClaimRecordNum','Line_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','CoIns','CoInsurance');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','Deductible','Deductible_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','EIN','Client_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','EmployeeFirstName','Contract_Holder_First_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','EmployeeLastName','Contract_Holder_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','GroupId','Group_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','PatientFirstName','Patient_First_Name'); 
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','PatientLastName','Patient_Last_Name');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','PayorId','Employee_Agreement_Number');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','ProviderName','Name_of_Performing_Provider');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','ReimbursementDate','Finalization_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','ServiceFrom','From_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','ServiceTo','Through_Date');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','ServiceTypeCode','Claim_Type');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','UserDefined1','COB_Amount');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('HighMarkMedicalClaim','UserDefined2','Adjustment_Date');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HighMarkMedical_ClaimIns', 'HighMarkMedical_ClaimIns', 'HighMark', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HighMarkMedical_ClaimIns','HighMarkMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HighMarkMedical_ClaimIns', 'HighMarkMedical_ClaimIns', 'PULL', 1, 'ftp\PrimePay\tocxc\claims\HIGHMARK', 'staging\PrimePay\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Highmark_PP_Med_*.txt', null, 'PrimePay', 'HighMark', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType]) 
VALUES ('HighMarkMedical_ClaimIns', 'HighMarkMedical_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\PrimePay\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'HighMark_Medical_schema.xml', 'PrimePay', 'HighMark', 'HighMarkMedicalClaim','H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HighMarkMedical_ClaimIns', 'HighMarkMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\PrimePay\in\claims', 'archive\PrimePay\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'Highmark_PP_Med_*.txt', null, 'PrimePay', 'HighMark', null);
 
Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('HighMarkMedical_ClaimIns','HighMarkMedical_ClaimIns','Y','Y');


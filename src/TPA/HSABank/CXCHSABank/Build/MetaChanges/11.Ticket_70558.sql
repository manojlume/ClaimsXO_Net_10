--UHC Medical Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('HSAB_UHCMedicalClaim','Claim','HSAB_UHCMedicalClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ClaimNumber','Claim_Reference_Number');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ClaimRecordNum','Service_Order');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','InNetwork','Network_Status');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','Location','Place_Of_Service_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','OrgCoins','CoInsurance_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','OrgCopay','Copay_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','OrgDeductible','Applied_To_Deductible');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PatientFirstName','Member_First_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PatientLastName','Member_Last_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PatientId','Patient_Number');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PatientDOB','Member_Date_Of_Birth');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','PayorId','Employee_ID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProcedureCode','Billed_Procedure_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderAddress1', 'Pay_To_Address_Street1');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderCity', 'Pay_To_Address_City');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderId', 'Pay_To_Identifier');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderName','Pay_To_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderState','Pay_To_Address_State');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ProviderZip','Pay_To_Address_Zip');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ReimbursementDate','Date_Processed2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ReimbursementType','Adjustment_Type');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','RenderingProviderLastName','Provider_Name');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ServiceFrom', 'Date_of_Service_From');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ServiceTo', 'Date_of_Service_To');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','ServiceTypeCode', 'Service_Code');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','TotalPatientLiability','Patient_Responsibility_Amount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('HSAB_UHCMedicalClaim','UserDefined1', 'Transaction_Type');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_UHC_Medical_ClaimIns', 'HSABank_UHC_Medical_ClaimIns', 'UHC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_UHC_Medical_ClaimIns','HSABank_UHC_Medical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_UHC_Medical_ClaimIns', 'HSABank_UHC_Medical_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\UHC', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_UHC_102266_HSAB_Claims_*.txt', null, 'HSAB', 'UHC', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('HSABank_UHC_Medical_ClaimIns', 'HSABank_UHC_Medical_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'UHC_Medical_schema.xml', 'HSAB', 'UHC', 'HSAB_UHCMedicalClaim', 'H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_UHC_Medical_ClaimIns', 'HSABank_UHC_Medical_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_UHC_102266_HSAB_Claims_*.txt', null, 'HSAB', 'UHC', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_UHC_Medical_ClaimIns','HSABank_UHC_Medical_ClaimIns','Y','Y');

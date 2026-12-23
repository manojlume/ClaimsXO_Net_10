--Aetna Weekly Medical Dental Claim Insert

INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('AetnaWeeklyMedicalDentalClaim','Claim','AetnaWeeklyMedicalDentalClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','AdjClaimNumber','OriginalClaimNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','AdjustmentType','AdjustmentIndicator');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','AmtAllowed','CoveredAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','AmtCharged','GrossBilledAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','AmtPaid','TotalPaidAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ClaimNumber','SourceClaimNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ClaimRecordNum','ExpenseLineNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','DependencyCode','MembersRelationshiptoEmployee');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','EmployeeFirstName','EmployeeFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','EmployeeLastName','EmployeeLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','GroupId','HierarchyLevel3');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','Location','PlaceofService');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','OrgCoins','CoinsuranceAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','OrgCopay','CopayAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','OrgDeductible','DeductibleAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','PatientFirstName','PatientFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','PatientLastName','PatientLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','PatientId','PatientAccountNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','PatientDOB','MembersDOB');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','PayorId','EmployeesSSNNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProcedureCode','CPT4ProcedureCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderAddress1', 'PaytoProviderAddress');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderAddress2', 'PaytoProviderAddress2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderCity', 'PaytoProviderCity');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderId', 'ServicingProviderTIN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderName','BillingProviderName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderNum','ServicingProviderNPI');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderState','PaytoProviderState');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ProviderZip','PaytoProviderZip');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ReimbursementDate','DateProcessed');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','RenderingProviderFirstName','ServicingProviderFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','RenderingProviderLastName','ServicingProviderLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ServiceFrom', 'DateServiceStarted');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','ServiceTo', 'DateServiceStopped');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','SubscriberId', 'NonEESSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','TotalPatientLiability','FSAEligibleMemberOOPAmt');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined1', 'ClaimCategory');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined2','ServicingProviderPIN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined3','ServicingProviderType');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined4','BenefitIdentificationCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined5','HierarchyLevel5');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined8','HierarchyLevel6');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AetnaWeeklyMedicalDentalClaim','UserDefined9','FSAEligibleNotCoveredAmount');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'Aetna', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns','HSABank_AetnaWeekly_Medical_Dental_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'PULL', 1, 'ftp\HSAB\tocxc\claims\Aetna', 'staging\HSAB\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Aetna_263842_HSAB_Claims_*.txt', null, 'HSAB', 'Aetna', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'INSERT_CLAIM', 2, 'staging\HSAB\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'AetnaWeekly_Medical_Dental_schema.xml', 'HSAB', 'Aetna', 'AetnaWeeklyMedicalDentalClaim');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'HSABank_AetnaWeekly_Medical_Dental_ClaimIns', 'CLAIMARCH', 3, 'staging\HSAB\in\claims', 'archive\HSAB\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'PROD_*_Aetna_263842_HSAB_Claims_*.txt', null, 'HSAB', 'Aetna', null);

INSERT INTO FileLifeCycle (FileTypeId, CycleId, NotifyOnFailure, NotifyOnSuccess)
Values ('HSABank_AetnaWeekly_Medical_Dental_ClaimIns','HSABank_AetnaWeekly_Medical_Dental_ClaimIns','Y','Y');

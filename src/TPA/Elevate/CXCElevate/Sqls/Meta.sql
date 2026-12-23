
--Elevate Client Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('ElevateClient','Client','ElevateClient');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','EmployerCode','EmployerId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','Name','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','CarrierId','CarrierId');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','StartDate','PlanStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','EndDate','PlanEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','RunOutDate','RunOutEndDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','MedDeductible','MedicalDeductibleIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','MedCopay','MedicalCopayIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','MedCoins','MedicalCoInsuranceIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','PharmaDeductible','RxDeductibleIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','PharmaCopay','RxCopayIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','PharmaCoins','RxCoInsuranceIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','Dental','DentalIsCovered');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateClient','PayTheProvider','MedicalPayTheProvider');



INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'Elevate', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'PULL', 1, N'ftp\Elevate\tocxc\xofilter', N'staging\Elevate\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Elevate_Control*.csv', null, 'Elevate', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'CLIENT_FILTER', null, 'Elevate', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'INSERT_CLIENT', 3, N'staging\Elevate\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'Elevate_Control_schema.xml', 'Elevate', null, 'ElevateClient');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'VALIDATE_CLIENT', 4, N'', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'Elevate', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'ARCHIVE', 5, N'staging\Elevate\in\xofilter', N'archive\Elevate\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Elevate_Control*.csv', null, 'Elevate', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Elevate_ClientIns', N'Elevate_ClientIns', N'Y', N'Y');


--Elevate Eligibility Insert

insert into CXCMapMaster (MapId, TableName, MapType) Values('ElevateEligibility','Eligibility','ElevateEligibility');

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','EmployerCode','EmployerID');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','EmployerName','EmployerName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','SubscriberFirstName','EmployeeFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','SubscriberLastName','EmployeeLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','SubscriberSSN','EmployeeSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','CoverageType','CoverageType');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','MemberFirstName','DependantFirstName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','MemberLastName' ,'DependantLastName');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','MemberSSN','DependantSSN');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','BenefitEffectiveDate','CoverageStartDate');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('ElevateEligibility','BenefitTermDate','CoverageEndDate');


INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'Elevate', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'PULL', 1, N'ftp\Elevate\tocxc\xofilter', N'staging\Elevate\in\xofilter', CAST(0x070068C461080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Elevate_Eligibility_*.csv', null, 'Elevate', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'TRUNCATE', 2, N'', NULL, CAST(0x0700F44AA9080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'ELIGIBILITY_FILTER', null, 'Elevate', null, null);

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'INSERT_ELIGIBILITY_FILTER', 3, N'staging\Elevate\in\xofilter', NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, 'Elevate_Eligibility_schema.xml', 'Elevate', null, 'ElevateEligibility');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'ARCHIVE', 4, N'staging\Elevate\in\xofilter', N'archive\Elevate\in\xofilter', CAST(0x0700C69414090000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', 'Elevate_Eligibility_*.csv', null, 'Elevate', null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Elevate_EligibilityIns', N'Elevate_EligibilityIns', N'Y', N'Y');



-- Elevate Excellus BSBC Medical Claim Insert
INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('ExcellusMedicalClaim','Claim','ExcellusMedicalClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','AdjustmentType','AdjustmentSeqNbr');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','AmtAllowed','AllowableAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','AmtCharged','AmountCharged');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','AmtPaid','LineItemPaidAmount'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ClaimNumber','ClaimID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ClaimRecordNum','Line-ItemSequenceNumber'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','CoIns','CoinsuranceAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','Copay','CopayAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','Deductible','DeductibleAmount'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','GroupId','GroupID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','EmployeeFirstName','SubscriberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','EmployeeLastName','SubscriberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','EmployerName','GroupName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','InNetwork','ProviderNetworkStatus');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PatientFirstName','MemberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PatientLastName','MemberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PatientId','Suffix');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PatientSSN','MemberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PatientGender','GenderCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','PayorId','SubscriberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderAddress1','AddressLine1');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderAddress2','AddressLine2');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderCity','AddressCity');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderId','PayeeProviderTaxID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderName','PayeeProviderName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderNum','PayeeProviderNationalPractitionerID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderState','ProviderAddressStateCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ProviderZip','ProviderAddressZipCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ReimbursementDate','ClaimPaidDateKey');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ServiceFrom','ServiceFromDateKey');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ServiceTo','ServiceToDateKey');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','ServiceTypeCode','ClaimTypeDescription');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','SubscriberId','SubscriberID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','UserDefined1','ClaimPayeeCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','UserDefined2','PatientAccountNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','UserDefined3','PayeeProviderIdentifier');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusMedicalClaim','UserDefined4','BirthDate');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ElevateExcellusMedical_ClaimIns', 'ElevateExcellusMedical_ClaimIns', 'EXCELLUS', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ElevateExcellusMedical_ClaimIns','ElevateExcellusMedical_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ElevateExcellusMedical_ClaimIns', 'ElevateExcellusMedical_ClaimIns', 'PULL', 1, 'ftp\Elevate\tocxc\claims\EXCELLUS', 'staging\Elevate\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRA Medical *.csv', NULL, 'Elevate', 'EXCELLUS', NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('ElevateExcellusMedical_ClaimIns', 'ElevateExcellusMedical_ClaimIns', 'INSERT_MEDICAL_CLAIM', 2, 'staging\Elevate\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Excellus_MedicalClaimRecord_schema.xml', 'Elevate', 'EXCELLUS', 'ExcellusMedicalClaim','H');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ElevateExcellusMedical_ClaimIns', 'ElevateExcellusMedical_ClaimIns', 'CLAIMARCH', 3, 'staging\Elevate\in\claims', 'archive\Elevate\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRA Medical *.csv', NULL, 'Elevate', 'EXCELLUS', NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ElevateExcellusMedical_ClaimIns','ElevateExcellusMedical_ClaimIns','Y','Y');


-- Elevate Excellus Pharma Claim Insert
INSERT INTO CXCMapMaster (MapId, TableName, MapType) Values('ExcellusPharmaClaim','Claim','ExcellusPharmaClaim');

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','AdjustmentType','ExcellusClaimAdjustmentSequenceNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','AmtAllowed','ExcellusAllowedAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','AmtCharged','MIBilledAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','AmtPaid','MIPaidAmount'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ClaimNumber','ExcellusClaimID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','Copay','MICopayAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','Deductible','MIDeductibleAmount'); 
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','TotalPatientLiability','MIOutofPocketAmount');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','GroupId','GroupID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','EmployeeFirstName','SubscriberName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','EmployerName','ExcellusGroupName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PatientFirstName','MIMemberFirstName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PatientLastName','MIMemberLastName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PatientId','MIMemberDependentNumber');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PatientSSN','MemberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PatientGender','MIGender');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','PayorId','SubscriberSSN');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderAddress1','MIPharmacyAddress');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderCity','MIPharmacyCity');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderId','MIPharmacyTaxID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderName','MIPharmacyName');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderNum','MISubmittedVendorID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderState','MIPharmacyState');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','ProviderZip','MIPharmacyZipCode');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','SubscriberId','MIMemberSubscriberID');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','UserDefined4','SubscriberDateofBirth');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','UserDefined5','MIDateofService');
INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('ExcellusPharmaClaim','UserDefined8','ExcellusPaidDate');


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('ElevateExcellusPharma_ClaimIns', 'ElevateExcellusPharma_ClaimIns', 'EXCELLUS', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('ElevateExcellusPharma_ClaimIns','ElevateExcellusPharma_ClaimIns',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ElevateExcellusPharma_ClaimIns', 'ElevateExcellusPharma_ClaimIns', 'PULL', 1, 'ftp\Elevate\tocxc\claims\EXCELLUS', 'staging\Elevate\in\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRA Rx *.csv', NULL, 'Elevate', 'EXCELLUS', NULL);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES ('ElevateExcellusPharma_ClaimIns', 'ElevateExcellusPharma_ClaimIns', 'INSERT_PHARMA_CLAIM', 2, 'staging\Elevate\in\claims', NULL, CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'Excellus_PharmaClaimRecord_schema.xml', 'Elevate', 'EXCELLUS', 'ExcellusPharmaClaim','P');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('ElevateExcellusPharma_ClaimIns', 'ElevateExcellusPharma_ClaimIns', 'CLAIMARCH', 3, 'staging\Elevate\in\claims', 'archive\Elevate\in\claims', CAST(0x07008C8647000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, 'HRA Rx *.csv', NULL, 'Elevate', 'EXCELLUS', NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('ElevateExcellusPharma_ClaimIns','ElevateExcellusPharma_ClaimIns','Y','Y');



-- Elevate Post Claim Insert Process

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_ClaimProc', 'Elevate_ClaimProc', 'CXC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_ClaimProc','Elevate_ClaimProc',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_ClaimProc', 'Elevate_ClaimProc', 'PRE_VALIDATE_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'Elevate', null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_ClaimProc', 'Elevate_ClaimProc', 'Validate_Claim', 2, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'Elevate', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_ClaimProc','Elevate_ClaimProc','Y','Y');


-- Prepare to Reprocess claims
INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_Prepare_ClaimReProc', 'Elevate_Prepare_ClaimReProc', 'Elevate', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_Prepare_ClaimReProc','Elevate_Prepare_ClaimReProc',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_Prepare_ClaimReProc', 'Elevate_Prepare_ClaimReProc', 'PREPARE_TO_REPROCESS_CLAIM', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'Elevate', null, null);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_Prepare_ClaimReProc','Elevate_Prepare_ClaimReProc','Y','Y');



-- Elevate Aggregate Claims

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_ClaimAgg', 'Elevate_ClaimAgg', 'CXC', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_ClaimAgg','Elevate_ClaimAgg',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_ClaimAgg', 'Elevate_ClaimAgg', 'Agg_Claim', 1, NULL, NULL, CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, null, 'Elevate', null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_ClaimAgg','Elevate_ClaimAgg','Y','Y');


-- Elevate Claim Gen
INSERT [dbo].[CXCMapMaster] ([MapId], [TableName], [MapType])  VALUES ('ElevateClaimGen', 'Claim', 'ElevateClaimGen')


INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'CarrierId', 'Carrier ID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'GroupId', 'Employer EIN Tax ID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PayorId', 'Subscriber SSN')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'EmployeeFirstName','Subscriber First Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'EmployeeMiddleName', 'Subscriber Middle Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'EmployeeLastName', 'Subscriber Last Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientFirstName', 'Patient First Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientMiddleName', 'Patient Middle Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientLastName', 'Patient Last Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientSSN', 'Patient SSN')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientDOB', 'Patient Date of Birth')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PatientGender', 'Patient Gender')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'DependencyCode', 'Patient Relationship to Subscriber')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'PlanId', 'Carrier Plan ID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ClaimNumber', 'Carrier Claim Number')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ClaimRecordNum', 'Service Line Number')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ReimbursementType', 'Adjustment Indicator')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ServiceFrom', 'Service Begin Date')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ServiceTo', 'Service End Date')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'Copay', 'Copay Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'Deductible', 'Deductible Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'AmtCharged', 'Billed Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'AmtAllowed', 'Insurance Allowed Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'AmtPaid', 'Insurance Paid Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'CoIns', 'Coinsurance Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'TotalPatientLiability', 'Patient Responsibility Amount')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ReimbursementDate', 'Claim Adjudication Date')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ServiceCode', 'Service Type Code')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'QME', 'Diagnosis Code')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProcedureCode', 'Procedure Code')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'InNetwork', 'In Network')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderName', 'Provider Facility Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderFirstName', 'Provider First Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderLastName', 'Provider Last Name')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderId', 'Provider Tax ID')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderAddress1', 'Provider Billing Address1')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderAddress2', 'Provider Billing Address2')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderCity', 'Provider Billing City')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderState', 'Provider Billing State')
INSERT [dbo].[CXCMap] ([MapId], [TableColumnName], [ColumnName]) VALUES ('ElevateClaimGen', 'ProviderZip', 'Provider Billing Zip')


INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_ClaimGen', 'Elevate_ClaimGen', 'Elevate', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_ClaimGen','Elevate_ClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');



INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_ClaimGen', 'Elevate_ClaimGen', 'GEN_CLAIM', 1, NULL, 'staging\Elevate\out\claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,NULL,'ElevateClaimGen_schema.xml', 'Elevate', NULL, 'ElevateClaimGen');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_ClaimGen', 'Elevate_ClaimGen', 'PUSH', 2, 'staging\Elevate\out\claims', 'ftp\Elevate\fromcxc\Claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'elevate_*.csv',NULL, 'Elevate', NULL, NULL);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_ClaimGen', 'Elevate_ClaimGen', 'ARCHIVE', 3, 'staging\Elevate\out\claims', 'archive\Elevate\out\claims', CAST(0x070046C323000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'elevate_*.csv',NULL, 'Elevate', NULL, NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_ClaimGen','Elevate_ClaimGen','Y','Y');


-- Elevate Claim Gen for Reprocess

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_RClaimGen', 'Elevate_RClaimGen', 'Elevate', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT INTO schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_RClaimGen','Elevate_RClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_RClaimGen', 'Elevate_RClaimGen', 'GEN_CLAIM_REPROCESS', 1, null, 'staging\Elevate\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, NULL, 'ElevateClaimGen_schema.xml', 'Elevate', NULL, 'ElevateClaimGen');


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_RClaimGen', 'Elevate_RClaimGen', 'Push_Claim', 2, 'staging\Elevate\out\claims', 'ftp\Elevate\fromcxc\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Elevate_REPROCESS_*.csv', NULL,'Elevate', NULL, NULL);


INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES ('Elevate_RClaimGen', 'Elevate_RClaimGen', 'CLAIMARCH', 3, 'staging\Elevate\out\claims', 'archive\Elevate\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Elevate_REPROCESS_*.csv', NULL, 'Elevate', NULL, NULL);


Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_RClaimGen','Elevate_RClaimGen','Y','Y');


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



-- Elevate Manual Claim Gen for Reprocess

INSERT FileTypeMaster (FileTypeId, FileTypeName, Owner, IsActive, ExpiresOn, XMLSchemaURI) 
VALUES ('Elevate_RManualClaimGen', 'Elevate_RManualClaimGen', 'Elevate', 'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

insert into schedule (ScheduleId , FileTypeId, ScheduleDateTime, NumberOfRetries, Active, [DayOfWeek]) 
Values ('Elevate_RManualClaimGen','Elevate_RManualClaimGen',  CAST(0x00009D8E00000000 AS DateTime), 3,'N','1,2,3,4,5,6');

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])   
VALUES ('Elevate_RManualClaimGen', 'Elevate_RManualClaimGen', 'GEN_MANUALCLAIM_REPROCESS', 1, NULL, 'staging\Elevate\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL, null, 'ElevateManualClaim_schema.xml', 'Elevate', null, 'ElevateManualClaimGen', null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('Elevate_RManualClaimGen', 'Elevate_RManualClaimGen', 'Push_Claim', 2, 'staging\Elevate\out\claims', 'ftp\Elevate\fromcxc\manual', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Elevate_REPROCESS_MANUAL_*.csv', null,'Elevate', null, null, null);

INSERT LifeCycle (CycleId, CycleName, CycleState, CycleStateSeq, CycleEntryPoint, CycleEndPoint, CycleStartTime, CycleEndTime, ContinueOnError, [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType],[ServiceType])  
VALUES ('Elevate_RManualClaimGen', 'Elevate_RManualClaimGen', 'CLAIMARCH', 3, 'staging\Elevate\out\claims', 'archive\Elevate\out\claims', CAST(0x0700000000000000 AS Time), CAST(0x07001A7118020000 AS Time), NULL,'Elevate_REPROCESS_MANUAL_*.csv', null, 'Elevate', null, null, null);

Insert into FileLifeCycle (FileTypeId, CycleId,NotifyOnFailure, NotifyOnSuccess)
Values ('Elevate_RManualClaimGen','Elevate_RManualClaimGen','Y','Y');



-- Processed flags

insert into Flag values('INVPLAN', 'Manual', 'Elevate', 'Employer not in Control file', 'Claim');
insert into Flag values('NOPART', 'Manual', 'Elevate', 'Participant SSN is missing in Claim', 'Claim');
insert into Flag values('INVPART', 'Manual', 'Elevate', 'Participant SSN in Claim is missing in Eligibility', 'Claim');
insert into Flag values('INVLH1CODE', 'Manual', 'Elevate', 'Participant SSN in Claim is not associated with the correct TPA Employer Code in Eligibility', 'Claim');
insert into Flag values('SDF', 'Manual', 'Elevate', 'Service Date does not fall within Coverage Period', 'Claim');


--MetaData for Metric update

INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Elevate_MetricUpdate', N'Elevate_MetricUpdate', N'Elevate', N'Y', CAST(0x00009CF000000000 AS DateTime), NULL);

INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Elevate_MetricUpdate', N'Elevate_MetricUpdate', CAST(0x00009D74011826C0 AS DateTime), 3, N'N', N'0,1,2,3,4,5,6');

INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType]) 
VALUES (N'Elevate_MetricUpdate', N'Elevate_MetricUpdate', N'METRIC_UPDATE', 1, NULL, NULL, CAST(0x070080D1F0080000 AS Time), CAST(0x070082357A0A0000 AS Time), N' ', null, null, 'Elevate', null, null);
 
INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Elevate_MetricUpdate', N'Elevate_MetricUpdate', N'Y', N'Y');


-- Elevate Audit
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Elevate_Audit', N'Elevate_Audit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Elevate_Audit', N'Elevate_Audit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'Elevate_Audit', N'Elevate_Audit', N'CXCAUDIT', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'Elevate', null, null, null);

INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Elevate_Audit', N'Elevate_Audit', N'Y', N'Y')


-- Elevate Audit For Reprocess
INSERT [dbo].[FileTypeMaster] ([FileTypeId], [FileTypeName], [Owner], [IsActive], [ExpiresOn], [XMLSchemaURI]) 
VALUES (N'Elevate_RAudit', N'Elevate_RAudit', N'CXC', N'Y', CAST(0x00011D5800000000 AS DateTime), NULL)


INSERT [dbo].[Schedule] ([ScheduleId], [FileTypeId], [ScheduleDateTime], [NumberOfRetries], [Active], [DayOfWeek]) 
VALUES (N'Elevate_RAudit', N'Elevate_RAudit', CAST(0x00009D8E00000000 AS DateTime), 1, N'N', N'1,2,3,4,5,6')


INSERT [dbo].[LifeCycle] ([CycleId], [CycleName], [CycleState], [CycleStateSeq], [CycleEntryPoint], [CycleEndPoint], [CycleStartTime], [CycleEndTime], [ContinueOnError], [Pattern],[ConfigFile],[TPAId], [CarrierId],[MapType], [ServiceType]) 
VALUES (N'Elevate_RAudit', N'Elevate_RAudit', N'CXCAUDIT_REPROCESS', 1, NULL, NULL, CAST(0x070050CFDF960000 AS Time), CAST(0x0700969203970000 AS Time), NULL, null, null, 'Elevate', null, null, null);


INSERT [dbo].[FileLifeCycle] ([FileTypeId], [CycleId], [NotifyOnFailure], [NotifyOnSuccess]) 
VALUES (N'Elevate_RAudit', N'Elevate_RAudit', N'Y', N'Y')
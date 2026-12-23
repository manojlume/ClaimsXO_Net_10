--Add mapping for AdjustmentType and ClaimRecordNum for HSAB DDKS

insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','AdjustmentType','Is_Adjusted');
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('DeltaDentalKSClaim','ClaimRecordNum','Claim_Line_Hcc_Id');

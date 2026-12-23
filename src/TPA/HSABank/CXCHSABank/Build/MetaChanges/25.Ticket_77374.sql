
-- Adding Claim Line Number mapping for Cigna medical claim insert
insert into CXCMap (MapId, TableColumnName, ColumnName) Values('CignaMedicalClaim','ClaimRecordNum','ClaimLineNumber');
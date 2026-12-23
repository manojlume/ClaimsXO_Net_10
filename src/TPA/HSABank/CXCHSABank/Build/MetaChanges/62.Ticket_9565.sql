-- Add mapping for Patient Responsibility for HSAB Ameritas Dental

INSERT INTO CXCMap (MapId, TableColumnName, ColumnName) Values('AmeritasDentalClaim','TotalPatientLiability', 'PATIENTRESPONSIBILITY');

--Update mapping for EXCLUDEDBYMAXIMUM and DENIEDAMOUNT for HSAB Ameritas Dental

update CXCMap
set TableColumnName = 'OtherPR'
where MapId = 'AmeritasDentalClaim'
and ColumnName = 'EXCLUDEDBYMAXIMUM'

update CXCMap
set TableColumnName = 'UserDefined2'
where MapId = 'AmeritasDentalClaim'
and ColumnName = 'DENIEDAMOUNT'
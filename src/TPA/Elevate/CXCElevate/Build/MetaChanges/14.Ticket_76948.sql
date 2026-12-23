-- remove mapping of PatientAccountNumber for ElevateClaimGen

Delete from CXCMap
where MapId = 'ElevateClaimGen'
and ColumnName = 'Patient Account Number'
and TableColumnName = 'PatientId'
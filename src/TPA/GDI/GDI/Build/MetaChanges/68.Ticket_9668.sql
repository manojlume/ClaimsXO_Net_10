UPDATE dbo.CXCMap
SET TableColumnName = 'ClaimNumber'
WHERE MapId = 'GDIALGClaimsImport'
  AND TableColumnName = 'Id'
  AND ColumnName = 'ExternalClaimNumber';

UPDATE dbo.CXCMap
SET TableColumnName = 'Id'
WHERE MapId = 'GDIALGClaimsImport'
  AND TableColumnName = 'ClaimNumber'
  AND ColumnName = 'TrackingNumber';

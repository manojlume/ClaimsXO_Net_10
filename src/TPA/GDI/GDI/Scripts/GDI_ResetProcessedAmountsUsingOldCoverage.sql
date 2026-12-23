-- Step 4: Reset regular amount fields based on OldBitFlag (QME)

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

-- Logging input values
PRINT '--- Resetting regular fields that have already been processed based on QME bit flag ---';

-- If Copay was previously processed (QME & 1 = 1), 
-- then reset Copay to 0

-- If Deductible was previously processed (QME & 2 = 2), 
-- then reset Deductible to 0

-- If CoIns was previously processed (QME & 4 = 4), 
-- then reset CoIns to 0
UPDATE Claim
SET    
    Copay = CASE WHEN CAST(QME AS INT) & 1 = 1 THEN 0 ELSE Copay END,
    Deductible = CASE WHEN CAST(QME AS INT) & 2 = 2 THEN 0 ELSE Deductible END,
    CoIns = CASE WHEN CAST(QME AS INT) & 4 = 4 THEN 0 ELSE CoIns END
WHERE TPAId = '$(TPAId)'
    AND CarrierId = '$(CarrierId)'
    AND EIN = '$(EIN)'
    AND ServiceType = '$(ServiceType)'
    AND ServiceFrom BETWEEN '$(FromDate)' AND '$(ToDate)'
    AND Processed IS NULL
    AND ProcessedDate IS NULL
    AND ISNULL(QME, '') != '';
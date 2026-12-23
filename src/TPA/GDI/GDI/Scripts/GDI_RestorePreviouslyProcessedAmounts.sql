-- Step 6: Based on the OldBitFlag , put back the amount(s) from org fields if amount in regular field is 0

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;



-- Step: Restore from Org fields if regular field is 0 AND it was previously processed (bit flag)
PRINT '--- Restoring values from Org fields to Regular fields ---';

-- If Copay was processed before (QME & 1 = 1), and
-- current Copay value is 0,
-- then restore it from OrgCopay
-- If Deductible was processed before (QME & 2 = 2), and
-- current Deductible value is 0,
-- then restore it from OrgDeductible
-- If CoIns was processed before (QME & 4 = 4), and
-- current CoIns value is 0,
-- then restore it from OrgCoins
UPDATE Claim
SET    
    Copay = CASE WHEN ISNULL(Copay, 0) = 0 AND CAST(QME AS INT) & 1 = 1 THEN OrgCopay ELSE Copay END,
    Deductible = CASE WHEN ISNULL(Deductible, 0) = 0 AND CAST(QME AS INT) & 2 = 2 THEN OrgDeductible ELSE Deductible END,
    CoIns = CASE WHEN ISNULL(CoIns, 0) = 0 AND CAST(QME AS INT) & 4 = 4 THEN OrgCoins ELSE CoIns END
WHERE TPAId = '$(TPAId)'
    AND CarrierId = '$(CarrierId)'
    AND EIN = '$(EIN)'
    AND ServiceType = '$(ServiceType)'
    AND ServiceFrom BETWEEN '$(FromDate)' AND '$(ToDate)'
    AND Processed = 'Y'
    AND ISNULL(QME, '') != '';

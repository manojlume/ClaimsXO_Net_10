SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

PRINT '--- TPAId: ' + '$(TPAId)' + ', CarrierId: ' + '$(CarrierId)' + ', EIN: ' + '$(EIN)' + ', ServiceType: ' + '$(ServiceType)';
PRINT '--- FromDate: ' + CONVERT(NVARCHAR, '$(FromDate)') + ', ToDate: ' + CONVERT(NVARCHAR, '$(ToDate)');
PRINT '--- Setting bit flag for already processed amount in QME';
PRINT '--- Setting bit flag for covered bucket based on latest coverage on QMECode';


-- Step 1: Update Claim table with calculated bit flags in QME & QMECode
-- QME     → Stores the OldBitFlag, representing which expense buckets had non-zero values (In Regular field) in the claim when it was originally processed.
-- QMECode → Stores the NewBitFlag, representing the currently covered expense buckets from the latest Control file (Client table).
-- Bit mapping used: Copay = 1 (binary 001), Deductible = 2(binary 010), Coinsurance = 4(binary 100)
-- Example: If Copay & Deductible are > 0, then QME = 1(binary 001) | 2 (binary 010) = 3 (binary 011)

UPDATE C
SET 
    QME = CAST(
        CASE WHEN ISNULL(C.Copay, 0) > 0 THEN 1 ELSE 0 END |
        CASE WHEN ISNULL(C.Deductible, 0) > 0 THEN 2 ELSE 0 END |
        CASE WHEN ISNULL(C.CoIns, 0) > 0 THEN 4 ELSE 0 END
    AS NVARCHAR(10)),

    QMECode = CAST(
        CASE 
            WHEN C.ServiceType = 'H' THEN 
                (CASE WHEN ISNULL(CL.MedCopay, 'N') = 'Y' THEN 1 ELSE 0 END) |
                (CASE WHEN ISNULL(CL.MedDeductible, 'N') = 'Y' THEN 2 ELSE 0 END) |
                (CASE WHEN ISNULL(CL.MedCoins, 'N') = 'Y' THEN 4 ELSE 0 END)
            WHEN C.ServiceType = 'P' THEN 
                (CASE WHEN ISNULL(CL.PharmaCopay, 'N') = 'Y' THEN 1 ELSE 0 END) |
                (CASE WHEN ISNULL(CL.PharmaDeductible, 'N') = 'Y' THEN 2 ELSE 0 END) |
                (CASE WHEN ISNULL(CL.PharmaCoins, 'N') = 'Y' THEN 4 ELSE 0 END)
            ELSE 0
        END
    AS NVARCHAR(10))
FROM Claim C
INNER JOIN Client CL
    ON C.TPAId = CL.TPAId
   AND C.CarrierId = CL.CarrierId
   AND C.EIN = CL.EIN
   AND C.ServiceFrom BETWEEN CL.StartDate AND CL.RunOutDate
WHERE 
    C.TPAId = '$(TPAId)'
    AND C.CarrierId = '$(CarrierId)'
    AND C.EIN = '$(EIN)'
    AND C.ServiceType = '$(ServiceType)'
    AND C.Processed IN ('Y', 'EXPNOTCOV');

-- Step 2: Restore original values from Org fields into regular Copay/Deductible/CoIns fields
-- Only reset fields where:
-- - The claim's originally processed flags (QME) different from the latest eligibility (QMECode)
-- - The Org field has non zero value
-- This ensures we only reset those claims for which coverages are changed

PRINT '--- Restoring all values from Org fields into regular fields';
PRINT '--- and resetting org fields';
PRINT '--- and resetting Processed & ProcessedDate ';
PRINT '--- for claims with at least one non zero amount (not already processed amount) in the newly covered buckets';

UPDATE Claim
SET 
    Copay = OrgCopay,
    Deductible = OrgDeductible,
    CoIns = OrgCoins,
    OrgCopay = 0,
    OrgDeductible = 0,
    OrgCoins = 0,
    Processed = NULL,
    ProcessedDate = NULL
WHERE TPAId = '$(TPAId)'
  AND CarrierId = '$(CarrierId)'
  AND EIN = '$(EIN)'
  AND ServiceType = '$(ServiceType)'
  AND ServiceFrom BETWEEN '$(FromDate)' AND '$(ToDate)'
  AND Processed IN ('Y', 'EXPNOTCOV')
  AND ISNULL(QME, '') != ''
  AND ISNULL(QMECode, '') != ''
  AND (
        -- If Copay is now covered, and
		-- Copay was not convered previously, and 
		-- Copay is non zero in claim feed, 
		-- then this claim needs to be reset, consider for on-demand processing.
        (CAST(QMECode AS INT) & 1 > 0 AND (CAST(QMECode AS INT) ^ CAST(QME AS INT)) & 1 > 0 AND ISNULL(OrgCopay, 0) != 0)
        OR
        -- Deductible:
        (CAST(QMECode AS INT) & 2 > 0 AND (CAST(QMECode AS INT) ^ CAST(QME AS INT)) & 2 > 0 AND ISNULL(OrgDeductible, 0) != 0)
        OR
        -- Coinsurance:
        (CAST(QMECode AS INT) & 4 > 0 AND (CAST(QMECode AS INT) ^ CAST(QME AS INT)) & 4 > 0 AND ISNULL(OrgCoins, 0) != 0)
	)	

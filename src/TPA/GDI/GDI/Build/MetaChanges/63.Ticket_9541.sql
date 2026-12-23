-- ======================================================================
-- DELETE SCRIPT FOR UHCCDD Medical Claim
-- ======================================================================

-- 1. Delete FileLifeCycle 
DELETE FROM FileLifeCycle WHERE FileTypeId = 'GDIUHCCDDMedical_ClaimIns' AND CycleId = 'GDIUHCCDDMedical_ClaimIns';

-- 2. Delete LifeCycle 
DELETE FROM LifeCycle WHERE CycleId = 'GDIUHCCDDMedical_ClaimIns';

-- 3. Delete Schedule
DELETE FROM schedule WHERE ScheduleId = 'GDIUHCCDDMedical_ClaimIns';

-- 4. Delete FileTypeMaster
DELETE FROM FileTypeMaster WHERE FileTypeId = 'GDIUHCCDDMedical_ClaimIns';

-- 5. Delete CXCMapMaster 
DELETE FROM CXCMapMaster WHERE MapId = 'UHCCDDMedicalClaim';

-- 6. Delete CXCMap
DELETE FROM CXCMap WHERE MapId = 'UHCCDDMedicalClaim';


-- ======================================================================
-- DELETE SCRIPT FOR UHCCCD Pharma Claim
-- ======================================================================

-- 1. Delete FileLifeCycle
DELETE FROM FileLifeCycle WHERE FileTypeId = 'GDIUHCCDDPharma_ClaimIns' AND CycleId = 'GDIUHCCDDPharma_ClaimIns';

-- 2. Delete LifeCycle
DELETE FROM LifeCycle WHERE CycleId = 'GDIUHCCDDPharma_ClaimIns';

-- 3. Delete Schedule 
DELETE FROM schedule WHERE ScheduleId = 'GDIUHCCDDPharma_ClaimIns';

-- 4. Delete FileTypeMaster
DELETE FROM FileTypeMaster WHERE FileTypeId = 'GDIUHCCDDPharma_ClaimIns';

-- 5. Delete CXCMapMaster 
DELETE FROM CXCMapMaster WHERE MapId = 'UHCCDDPharmaClaim';

-- 6. Delete CXCMap 
DELETE FROM CXCMap WHERE MapId = 'UHCCDDPharmaClaim';


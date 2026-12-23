UPDATE LifeCycle
SET CycleState = 'INSERT_MEDICAL_CLAIM',
    [ConfigFile] = 'UHCMedical_schema.xml',
    [MapType] = 'UHCMedicalClaim'
WHERE CycleId = 'GDIUHCCDDMedical_ClaimIns' and CycleState='INSERT_MEDICAL_CDD_CLAIM' and CycleStateSeq='2'


UPDATE LifeCycle
SET CycleState  = 'INSERT_PHARMA_CLAIM',
    [ConfigFile] = 'UHCPharma_schema.xml',
    [MapType]    = 'UHCPharmaClaim'
WHERE CycleId = 'GDIUHCCDDPharma_ClaimIns'  and CycleState='INSERT_PHARMA_CDD_CLAIM' and CycleStateSeq='2'

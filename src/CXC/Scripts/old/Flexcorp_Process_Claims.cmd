Call SetEnv.cmd

CXCEngine KPClaimIns KPClaim
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i UpdateFlexCorpKPWithPPDBNumber.sql


rem CXCEngine CignaTNMedicalClaimIns CignaTNMedicalClaim
rem CXCEngine CignaTNPharmaClaimIns CignaTNPharmaClaim
rem CXCEngine DeltaTNDntlClaimIns DeltaTNDntlClaim
rem CXCEngine GuardDntlClaimIns GuardDntlClaim
rem CXCEngine HumanaVisionClaimIns HumanaVisionClaim
rem CXCEngine VSPVisionClaimIns VSPVisionClaim



CXCEngine FlexCorpProc FlexCorpProc
CXCEngine FlexCorpAgg FlexCorpAgg
CXCEngine FlexCorpGen FlexCorpGen


CXCEngine FlexCorpAudit FlexCorpAudit
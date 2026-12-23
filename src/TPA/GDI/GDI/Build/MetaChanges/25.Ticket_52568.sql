update LifeCycle set CycleEntryPoint = 'ftp\GDI\tocxc\claims\CtCare', Pattern = 'CCI_GDI_CCOMM_HRATPA_*.txt' where cycleid = 'GDIFacetsCtCare_ClaimIns' and CycleState = 'PULL'
update LifeCycle set Pattern = 'CCI_GDI_CCOMM_HRATPA_*.txt' where cycleid = 'GDIFacetsCtCare_ClaimIns' and CycleState = 'CLAIMARCH'

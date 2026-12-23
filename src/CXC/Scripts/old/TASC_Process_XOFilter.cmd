Call SetEnv.cmd

CXCEngine.exe From_TWI_XOFilter TWI_XOFilter

CXCEngine.exe XOFilterProc CXC_XOFilter

CXCEngine.exe TO_ABCBS_XOFilter ABCBS_XOFilter
CXCEngine.exe BCBSIL_XOFilterGen BCBSIL_XOFilterGen
if %DATE:~0,3%==Mon ( CXCEngine.exe BCBSMI_XOFilterGen BCBSMI_XOFilterGen)

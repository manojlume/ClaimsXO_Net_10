Call SetEnv.cmd

CXCEngine.exe ProviderReportGen ProviderReportGen
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i Update_ProviderFaxNumber.sql
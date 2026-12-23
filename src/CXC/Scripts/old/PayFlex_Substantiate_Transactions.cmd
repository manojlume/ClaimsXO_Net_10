Call SetEnv.cmd

SETLOCAL ENABLEDELAYEDEXPANSION
 
rem CXCEngine.exe PayFlex_EligibilityFilterIns PayFlex_EligibilityFilterIns
 
CXCEngine.exe PayFlex_TransactionIns PayFlex_TransactionIns
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_DeleteOldTransactions.sql
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_ReverseGroupMap_Transactions.sql
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_Reset_Transactions.sql
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlex_CheckDuplicateTransaction PayFlex_CheckDuplicateTransaction 
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlex_TransactionProc PayFlex_TransactionProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlex_SubstantiationProc PayFlex_SubstantiationProc
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlex_ClaimMatch PayFlex_ClaimMatch
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlex_Substantiated_TransactionsGen PayFlex_Substantiated_TransactionsGen
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

CXCEngine.exe PayFlexTransactions_Audit PayFlexTransactions_Audit
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i PayFlex_UpdateStats.sql 

 

Call SetEnv.cmd
sqlcmd -E -S %CXCHOST% -d %CXCDB% -i get_exceptions.sql

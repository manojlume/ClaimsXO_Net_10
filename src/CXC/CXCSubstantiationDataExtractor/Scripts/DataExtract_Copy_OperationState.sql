SET QUOTED_IDENTIFIER ON
GO
 
delete from $(TODB).dbo.$(TODB_TABLENAME)
 
 
set identity_insert $(TODB).dbo.$(TODB_TABLENAME) on
insert into $(TODB).dbo.$(TODB_TABLENAME)
(Id, TpaId, OperationName, TimeStamp, ExitCode, State)
select Id, TpaId, OperationName, TimeStamp, ExitCode, State
FROM $(FROMDB).dbo.$(FROMDB_TABLENAME) 
set identity_insert $(TODB).dbo.$(TODB_TABLENAME) off
GO


SET QUOTED_IDENTIFIER ON
GO
 
delete from [OperationState]  
 
 
set identity_insert [OperationState] on
insert into [OperationState] 
(Id, TpaId, OperationName, TimeStamp, ExitCode, State)
select Id, TpaId, OperationName, TimeStamp, ExitCode, State
FROM $(FROMDB).dbo.[OperationState] 
set identity_insert [OperationState] off
GO


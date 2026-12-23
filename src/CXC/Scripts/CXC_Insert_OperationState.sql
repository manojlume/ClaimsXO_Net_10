SET QUOTED_IDENTIFIER ON
GO

Insert into $(TODB).dbo.[OperationState] (TpaId, OperationName, TimeStamp, ExitCode, State) 
values
('$(TpaId)', '$(OperationName)', GetDate(), $(ExitCode), '$(State)');
GO
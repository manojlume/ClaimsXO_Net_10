SET QUOTED_IDENTIFIER ON
GO

Insert into $(TODB).dbo.[OperationStateData] (TpaId, OperationName, TimeStamp, ExitCode, State) 
values
('$(TpaId)', '$(OperationName)', GetDate(), $(ExitCode), '$(State)');
GO

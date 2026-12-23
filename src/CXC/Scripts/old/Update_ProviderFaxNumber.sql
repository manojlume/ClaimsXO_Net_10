SET QUOTED_IDENTIFIER ON
GO

update Provider set FaxNumber='4698939719' , status='VALIDATED', LastUpdatedDate=GETDATE() where Status='PENDING'
GO

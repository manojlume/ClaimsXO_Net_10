SET QUOTED_IDENTIFIER ON
GO

DROP INDEX [IDX_Processed_Covering] ON [dbo].[Claim] 

ALTER TABLE [dbo].[Claim] ALTER COLUMN PaytheProvider nvarchar(10) null; 
ALTER TABLE [dbo].[Claim] ALTER COLUMN ReimbursementType nvarchar(10) null; 
ALTER TABLE [dbo].[Claim] ALTER COLUMN Program nvarchar(10) null; 

CREATE NONCLUSTERED INDEX [IDX_Processed_Covering] ON [dbo].[Claim] 
( 
    [Processed] ASC 
) 
INCLUDE ( [TPAId], 
[ReimbursementType], 
[ServiceRecordNum]) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY] 
GO 

ALTER TABLE [dbo].[ClaimArchive] ALTER COLUMN PaytheProvider nvarchar(10) null; 
ALTER TABLE [dbo].[ClaimArchive] ALTER COLUMN ReimbursementType nvarchar(10) null; 
ALTER TABLE [dbo].[ClaimArchive] ALTER COLUMN Program nvarchar(10) null;

ALTER TABLE [dbo].[ConsolidatedClaim] ALTER COLUMN ReimbursementType nvarchar(10) not null;
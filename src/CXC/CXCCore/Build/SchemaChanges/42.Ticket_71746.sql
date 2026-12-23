 DROP INDEX [IDX_ServiceRecordNum] ON [dbo].[Claim] 
 DROP INDEX [IDX_Processed_Covering] ON [dbo].[Claim] 
 DROP INDEX [IDX_UnprocessedDupCheck] ON [dbo].[Claim] 
 
  
 ALTER TABLE dbo.Claim DROP COLUMN  ServiceRecordNum;

 alter table [dbo].[claim] add PatientGender nvarchar(1) null

 ALTER TABLE dbo.Claim ADD ServiceRecordNum  AS ClaimNumber + '-' + ClaimRecordNum + '-' + ServiceType + '-' + CarrierId + '-' + EIN PERSISTED  NOT NULL ;
 CREATE NONCLUSTERED INDEX [IDX_ServiceRecordNum] ON [dbo].[Claim] 
 (
 	[ServiceRecordNum] ASC
 )WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]

  
CREATE NONCLUSTERED INDEX [IDX_Processed_Covering] on
Claim (Processed)
INCLUDE (TPAId, ReimbursementType, ServiceRecordNum)    


CREATE NONCLUSTERED INDEX [IDX_UnprocessedDupCheck] ON [dbo].[Claim] 
( 
[TPAId] ASC, 
[ServiceRecordNum] ASC, 
[ReimbursementType] ASC, 
[Processed] 
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY] 
GO


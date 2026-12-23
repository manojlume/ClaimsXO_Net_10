DROP INDEX [IDX_DupCheckKeyDT] ON [dbo].[DebitCardTransaction]  
ALTER TABLE dbo.DebitCardTransaction DROP COLUMN  DupCheckKey;
ALTER TABLE dbo.DebitCardTransaction ADD SettlementDate date null;
ALTER TABLE DebitCardTransaction
ADD DupCheckKey AS (TPATransactionID +'-' + Channel +'-' + EIN) PERSISTED NOT NULL


CREATE NONCLUSTERED INDEX [IDX_DupCheckKeyDT] ON [dbo].DebitCardTransaction 
(
[TPAId] ASC,
[DupCheckKey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO

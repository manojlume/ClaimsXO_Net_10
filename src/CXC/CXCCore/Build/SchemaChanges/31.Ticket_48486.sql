

--Add a computed column in DT Table
ALTER TABLE DebitCardTransaction
ADD DupCheckKey AS (TPATransactionID +'-' + Channel +'-' + EIN) PERSISTED NOT NULL


--Add index in DT table based on DupCheckKey column
CREATE NONCLUSTERED INDEX [IDX_DupCheckKeyDT] ON [dbo].DebitCardTransaction 
(
[TPAId] ASC,
[DupCheckKey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO
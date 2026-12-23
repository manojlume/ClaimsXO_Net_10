--- Note: This is done because DupCheckKey is a computed column. 
drop index IDX_DupCheckKeyDT on debitcardtransaction
alter table debitcardtransaction drop column DupCheckKey


alter table debitcardtransaction add TPAStatus nvarchar(20) null;
alter table debitcardtransaction add AccountType nvarchar(10) null;
alter table debitcardtransaction add [Type] nvarchar(10) null;
alter table debitcardtransaction add Division nvarchar(100) null;
alter table debitcardtransaction add UserDefined1 nvarchar(30) null;
alter table debitcardtransaction add UserDefined2 nvarchar(30) null;
alter table debitcardtransaction alter column TPATransactionId nvarchar(50) not null


ALTER TABLE DebitCardTransaction
ADD DupCheckKey AS (TPATransactionID +'-' + Channel +'-' + EIN) PERSISTED NOT NULL

CREATE NONCLUSTERED INDEX [IDX_DupCheckKeyDT] ON [dbo].DebitCardTransaction 
(
[TPAId] ASC,
[DupCheckKey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO


alter table substantiatedtransaction alter column TPATransactionId nvarchar(50) not null
alter table substantiatedtransaction alter column ClaimNumber nvarchar(50) not null

alter table FinalizedTransaction alter column TPATransactionId nvarchar(50) not null

alter table ReversalHistory alter column FinalizedTPATransactionId nvarchar(50) null
alter table ReversalHistory alter column TPATransactionId nvarchar(50) not null


alter table  [dbo].[SubstantiatedTransactionsData] drop constraint [DF_CXC_SubstantiatedTransactionsData_RecordInsertDate]
alter table  [dbo].[SubstantiatedTransactionsData] drop column RecordInsertDate
alter table  [dbo].[SubstantiatedTransactionsData] add TransactionProviderName nvarchar(100) null
alter table [dbo].[SubstantiatedTransactionsData] add  [RecordInsertDate] [datetime]  constraint [DF_CXC_SubstantiatedTransactionsData_RecordInsertDate] default getdate() NOT NULL
exec sp_rename 'dbo.SubstantiatedTransactionsData.ProviderName', 'ClaimProviderName', 'COLUMN'


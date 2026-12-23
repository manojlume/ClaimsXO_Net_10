UPDATE [dbo].[FileTypeMaster] SET [FileTypeId] = N'TASCST_Transactions_Audit', [FileTypeName] = N'TASCST_Transactions_Audit'
WHERE [FileTypeId] = N'TASCSTTransactions_Audit';

UPDATE [dbo].[Schedule] SET [ScheduleId] = N'TASCST_Transactions_Audit', [FileTypeId] = N'TASCST_Transactions_Audit'
WHERE [ScheduleId] = N'TASCSTTransactions_Audit';

UPDATE [dbo].[LifeCycle] SET [CycleId] = N'TASCST_Transactions_Audit', [CycleName] = N'TASCST_Transactions_Audit'
WHERE [CycleId] = N'TASCSTTransactions_Audit';

UPDATE [dbo].[FileLifeCycle] SET [FileTypeId] = N'TASCST_Transactions_Audit', [CycleId] = N'TASCST_Transactions_Audit' 
WHERE [FileTypeId] = N'TASCSTTransactions_Audit'
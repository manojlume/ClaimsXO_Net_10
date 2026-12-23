SET QUOTED_IDENTIFIER ON
GO

delete from SubstantiatedTransaction where id in
(	select id from PurgeTemp where TableName = 'SubstantiatedTransaction'
)

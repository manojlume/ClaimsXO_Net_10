SET QUOTED_IDENTIFIER ON
GO

delete from DebitcardTransaction where id in
(	select id from PurgeTemp where TableName = 'DebitcardTransaction'
)
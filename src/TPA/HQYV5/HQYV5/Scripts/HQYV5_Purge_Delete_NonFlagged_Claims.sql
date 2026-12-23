SET QUOTED_IDENTIFIER ON
GO

delete top ($(BatchSize)) from Claim where id in
(	select id from PurgeTemp where TableName = 'Claim'
)
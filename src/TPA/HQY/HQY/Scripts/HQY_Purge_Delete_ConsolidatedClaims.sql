SET QUOTED_IDENTIFIER ON
GO

delete top ($(BatchSize)) from ConsolidatedClaim where id in
(	select id from PurgeTemp where TableName = 'ConsolidatedClaim'
)
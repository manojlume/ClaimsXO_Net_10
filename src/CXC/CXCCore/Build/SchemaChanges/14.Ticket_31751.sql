SET QUOTED_IDENTIFIER ON
GO

create table PurgeTemp (
	TableName nvarchar(50) null,
	Id int null,
	Value nvarchar(70) null
)
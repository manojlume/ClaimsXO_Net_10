SET QUOTED_IDENTIFIER ON
GO

create table EmployerRule (
	Id int IDENTITY(1,1) not null,
	TPAId nvarchar(20) not null,
	TPAEmployerId nvarchar(50) not null,
	EmployerName nvarchar(100) not null,
	CrossoverDate date null,
	RuleName nvarchar(50) not null,
	RuleValue nvarchar(50) not null
)
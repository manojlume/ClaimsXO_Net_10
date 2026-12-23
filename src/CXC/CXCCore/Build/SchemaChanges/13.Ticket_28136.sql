SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Metric]( 
    [Id] [int] IDENTITY(1,1) NOT NULL, 
    [TPAId] [nvarchar](20) NOT NULL, 
    [Type] [nvarchar](20) NOT NULL, 
    [Year] int NOT NULL, 
    [Name] [nvarchar](40) NOT NULL, 
    [Value] [nvarchar](20) NOT NULL, 
    [IsLatest] [bit] NOT NULL, 
    [AsOnDate] [datetime] NOT NULL, 
    [ValueType] [nvarchar](10) NOT NULL, 
CONSTRAINT [PK_Metric] PRIMARY KEY CLUSTERED 
( 
    [Id] ASC 
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY] 
) ON [PRIMARY]

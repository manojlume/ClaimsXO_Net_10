SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[OperationState]( 
    [Id] [int] NOT NULL Identity(1,1), 
    [TpaId] [nvarchar](20) NOT NULL, 
    [OperationName] [nvarchar](100) NOT NULL, 
    [TimeStamp] [datetime] NOT NULL, 
    [ExitCode] [int] NULL, 
    [State] [nvarchar](15) NOT NULL 
    CONSTRAINT [PK_OperationState] PRIMARY KEY CLUSTERED 
( 
    [Id] ASC 
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY] 
) ON [PRIMARY]
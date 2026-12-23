SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FinalizedClaim](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TPAId] [nvarchar](20) NOT NULL,
	[CrossoverDate] [date] NOT NULL,
	[ClaimNumber] [nvarchar](50) NOT NULL,
	[XOFileName] [nvarchar](100) NOT NULL,
	[Status] [nvarchar](20) NULL,
	[LastUpdatedDateTime] [datetime] NULL
 CONSTRAINT [PK_FinalizedClaim] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]


 
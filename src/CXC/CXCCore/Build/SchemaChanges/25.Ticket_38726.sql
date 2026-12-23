CREATE TABLE [dbo].[ReversalHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TPAId] [nvarchar](20) NOT NULL,
	[FinalizedTPATransactionId] [nvarchar](20) NULL,
	[FinalizedConsolidatedClaimId] [int] NULL,
	[FinalizedClaimNumber][nvarchar](50) NULL,
	[TPATransactionId] [nvarchar](20) NOT NULL,
	[ConsolidatedClaimId] [int] NOT NULL,
	[ClaimNumber] [nvarchar](50) NOT NULL,
	[TransactionAmt] [money] NOT NULL,
	[ClaimBalanceAmt] [money] NOT NULL,
	[MatchedAmt] [money] NOT NULL,
	[MatchingRule] [nvarchar](20) NOT NULL,
	[TransactionStatus] [nvarchar](20) NOT NULL,
	[ClaimStatus] [nvarchar](20) NOT NULL,
	[SubstantiationDateTime] [datetime] NOT NULL,
	[ReversalDateTime] [datetime] NOT NULL,
	[CXCSubstantiatedTransactionId] [int] NOT NULL
 CONSTRAINT [PK_ReversalHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER Table SubstantiatedTransaction ALTER column [MatchingRule] nvarchar(20) not null
GO
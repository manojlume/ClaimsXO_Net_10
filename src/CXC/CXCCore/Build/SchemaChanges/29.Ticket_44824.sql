CREATE TABLE [dbo].[STZeroAmt](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TPAId] [nvarchar](20) NOT NULL,
	[TransactionId] [int] NOT NULL,
	[TPAParentTransactionId] [nvarchar](20) NULL,
	[TPATransactionId] [nvarchar](20) NOT NULL,
	[CarrierId] [nvarchar](20) NULL,
	[Channel] [nvarchar](20) NOT NULL,
	[EIN] [nvarchar](20) NOT NULL,
	[ConsolidatedClaimId] [int] NOT NULL,
	[ClaimNumber] [nvarchar](30) NOT NULL,
	[Amt] [money] NOT NULL,
	[Status] [nvarchar](20) NULL,
	[IsDeleted] [bit] NOT NULL,
	[LastUpdatedDate] [datetime] NULL,
	[MatchingRule] [nvarchar](20) NOT NULL,
	[SubstantiationOrder] [int] NOT NULL
) 
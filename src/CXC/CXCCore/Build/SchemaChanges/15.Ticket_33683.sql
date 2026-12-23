SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DiscountedCopay](
	[TPAId] [nvarchar](20) NOT NULL,
	[CarrierId] [nvarchar](20) NOT NULL,
	[EIN] [nvarchar](50) NULL,
	[Channel] [nvarchar](20) NULL,
	[Providers] [nvarchar](500) NULL,
	[Copay] [smallmoney] NULL,
	[DiscountedCopay] [smallmoney] NULL,
	[FlagNonDiscountedProviders] [bit] NOT NULL,
	[FlagNonDiscountedCopay] [bit] NOT NULL 
)  ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChangeLog]    Script Date: 08/20/2018 11:56:44 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[ChangeLog](
	[ChangeId] [int] IDENTITY(1,1) NOT NULL,
	[Folder] [varchar](256) NOT NULL,
	[ScriptNumber] [smallint] NOT NULL,
	[ScriptName] [varchar](512) NOT NULL,
	[StartDate] [datetime] NOT NULL,
	[CompleteDate] [datetime] NULL,
	[AppliedBy] [varchar](128) NOT NULL,
	[ScriptStatus] [tinyint] NOT NULL,
	[ScriptOutput] [varchar](max) NOT NULL,
 CONSTRAINT [PK_ChangeLog] PRIMARY KEY CLUSTERED 
(
	[ChangeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]


CREATE UNIQUE NONCLUSTERED INDEX [IX_ChangeLog] ON [dbo].[ChangeLog]
(
	[Folder] ASC,
	[ScriptNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
GO



GO
SET ANSI_PADDING OFF
GO
SET IDENTITY_INSERT [dbo].[ChangeLog] ON 

GO
INSERT [dbo].[ChangeLog] ([ChangeId], [Folder], [ScriptNumber], [ScriptName], [StartDate], [CompleteDate], [AppliedBy], [ScriptStatus], [ScriptOutput]) VALUES (1, N'1.CXCCore_SchemaChanges', 1, N'1.Ticket_24607.sql', CAST(N'2018-08-20 11:54:54.527' AS DateTime), CAST(N'2018-08-20 11:54:54.550' AS DateTime), N'dbo', 1, N'')
GO
INSERT [dbo].[ChangeLog] ([ChangeId], [Folder], [ScriptNumber], [ScriptName], [StartDate], [CompleteDate], [AppliedBy], [ScriptStatus], [ScriptOutput]) VALUES (2, N'1.CXCCore_SchemaChanges', 2, N'2.Ticket_25570.sql', CAST(N'2018-08-20 11:54:54.550' AS DateTime), CAST(N'2018-08-20 11:54:54.553' AS DateTime), N'dbo', 1, N'')
GO
INSERT [dbo].[ChangeLog] ([ChangeId], [Folder], [ScriptNumber], [ScriptName], [StartDate], [CompleteDate], [AppliedBy], [ScriptStatus], [ScriptOutput]) VALUES (3, N'1.CXCCore_SchemaChanges', 3, N'3.Ticket_25615.sql', CAST(N'2018-08-20 11:54:54.553' AS DateTime), CAST(N'2018-08-20 11:54:54.557' AS DateTime), N'dbo', 1, N'')
GO
SET IDENTITY_INSERT [dbo].[ChangeLog] OFF
GO

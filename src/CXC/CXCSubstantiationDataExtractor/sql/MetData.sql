insert into WorkflowState values (1,'PayFlex','FeedsData',0,null)
insert into WorkflowState values (2,'PayFlex','FlagData',0,null)
insert into WorkflowState values (3,'PayFlex','ClaimsData',0,null)
insert into WorkflowState values (4,'PayFlex','CarrierData',0,null)
insert into WorkflowState values (5,'PayFlex','TransactionsData',0,null)
insert into WorkflowState values (6,'PayFlex','SubstantiatedTransactionsData',0,null)
insert into WorkflowState values (7,'PayFlex','EmployerReportData',0,null)
insert into WorkflowState values (8,'PayFlex','EmployerMatchingReportData',0,null)
insert into WorkflowState values (9,'PayFlex','ClaimsAuditReportData',0,null)
insert into WorkflowState values (10,'PayFlex','TransactionsAuditReportData',0,null)
insert into WorkflowState values (11,'PayFlex','DashboardData',0,null)
--insert into WorkflowState values (12,'PayFlex','OperationStateData',0,null)
insert into WorkflowState values (12,'PayFlex','ChecksumData',0,null)
insert into WorkflowState values (13,'PayFlex','CompleteProcess',0,null)

								 

insert into [WorkflowMaxIdInserted] values ('PayFlex','Claim',0)
insert into [WorkflowMaxIdInserted] values ('PayFlex','ConsolidatedClaim',0)
insert into [WorkflowMaxIdInserted] values ('PayFlex','DebitCardTransaction',0)
insert into [WorkflowMaxIdInserted] values ('PayFlex','SubstantiatedTransaction',0)

/*Meta data for user related tables*/
-- Role Table 
SET IDENTITY_INSERT [dbo].[Role] ON 
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (1, N'vendor_cxc_admin', NULL)
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (2, N'tpa_payflex_admin', NULL)
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (3, N'tpa_payflex_user', NULL)
SET IDENTITY_INSERT [dbo].[Role] OFF

SET IDENTITY_INSERT [dbo].[User] ON 
INSERT [dbo].[User] ([UserId], [UserFirstName], [UserLastName], [UserLogin], [Pswd], [EmailId], [IsApproved], [PswdQuestion], [PswdAnswer], [IsLockedOut], [LockedOutDate], [FailedLoginAttemptCount], [PasswordResetToken], [PasswordResetExpiration], [IsLoggedIn], [CreatedDate], [LastLoginDate], [IPAddress], [Deactivated]) VALUES (1, N'pRfPyn1Q0ATLZY//8YoDgw==', N'd4iQdUYflDb4ahSMuU4XiQ==', N'n3jKTZPn0d1XEjdxEhT75g==', N'j+/8s0zRksAuvfpc3AtHcA==', N'LJrPPBfOKuGv0I/MSNbWdTCRSDf0sPi5cv8WvBgo8vA=', 1, NULL, NULL, 0, NULL, 0, NULL, NULL, 1, CAST(N'2016-04-22 00:00:00.000' AS DateTime), CAST(N'2019-07-24 03:12:28.387' AS DateTime), N'::1', NULL)
INSERT [dbo].[User] ([UserId], [UserFirstName], [UserLastName], [UserLogin], [Pswd], [EmailId], [IsApproved], [PswdQuestion], [PswdAnswer], [IsLockedOut], [LockedOutDate], [FailedLoginAttemptCount], [PasswordResetToken], [PasswordResetExpiration], [IsLoggedIn], [CreatedDate], [LastLoginDate], [IPAddress], [Deactivated]) VALUES (2, N'4NsowSwsNRi+AoXXYsIrwg==', N'ZkVg1jt5wEymceXvhty/9Q==', N'vH2wq5wSKhocbe0G6IZfYg==', N'49GlJ1YetamXoJJjTtyuXw==', N'Qbfe2C5WmweFSoYjWBEI+172zHa1CiJ2Ja/2ufjeZ0w=', 1, NULL, NULL, 0, NULL, 0, NULL, NULL, NULL, CAST(N'2016-04-22 00:00:00.000' AS DateTime), NULL, NULL, NULL)
INSERT [dbo].[User] ([UserId], [UserFirstName], [UserLastName], [UserLogin], [Pswd], [EmailId], [IsApproved], [PswdQuestion], [PswdAnswer], [IsLockedOut], [LockedOutDate], [FailedLoginAttemptCount], [PasswordResetToken], [PasswordResetExpiration], [IsLoggedIn], [CreatedDate], [LastLoginDate], [IPAddress], [Deactivated]) VALUES (3, N'AiuokEIu0g6yZFK57WqSiw==', N'0ukuWFoHQCF8Gz+LIasoag==', N'/O4dVXU50EJ/EJX/NiOjZw==', N'e3VtlNG8ytymh4vULeoRMw==', N'yx368n0t/P6zKzWl22uF+z1yYvkdeiA2QoX8byuwf7M=', 1, NULL, NULL, 0, NULL, 0, NULL, NULL, 1, CAST(N'2016-07-28 00:00:00.000' AS DateTime), CAST(N'2019-07-15 16:09:44.830' AS DateTime), N'::1', NULL)
INSERT [dbo].[User] ([UserId], [UserFirstName], [UserLastName], [UserLogin], [Pswd], [EmailId], [IsApproved], [PswdQuestion], [PswdAnswer], [IsLockedOut], [LockedOutDate], [FailedLoginAttemptCount], [PasswordResetToken], [PasswordResetExpiration], [IsLoggedIn], [CreatedDate], [LastLoginDate], [IPAddress], [Deactivated]) VALUES (4, N'awcAgJHUdJ1OgS55PzZOQw==', N'rzpSj+Zfpa9n9qmtnL9bJQ==', N'l3d0u0JPSRD2inM2MBRcTg==', N'tRUn+sBo6YPmNxOcVrEFSw==', N'jo9jEyzXck9AF+mtQQV7LfCJ8BhTj2XbuJ7KnqPtwDw=', 1, NULL, NULL, 0, NULL, 0, NULL, NULL, NULL, CAST(N'2016-07-28 00:00:00.000' AS DateTime), NULL, NULL, NULL)
INSERT [dbo].[User] ([UserId], [UserFirstName], [UserLastName], [UserLogin], [Pswd], [EmailId], [IsApproved], [PswdQuestion], [PswdAnswer], [IsLockedOut], [LockedOutDate], [FailedLoginAttemptCount], [PasswordResetToken], [PasswordResetExpiration], [IsLoggedIn], [CreatedDate], [LastLoginDate], [IPAddress], [Deactivated]) VALUES (5, N'nel2cvd0JK/ERA4H0pHHMw==', N'88VDCfnn72gtVgoEz5axRg==', N'So3nxC+EWneAyV/3HG8jkg==', N'/LQ+cE6ClWuNOYIF2dHTow==', N'NicxrhOMfzDPeEocu0c2jUf4VJmSzPKbkb8ADZmbvmE=', 1, NULL, NULL, 0, NULL, 0, NULL, NULL, NULL, CAST(N'2016-07-28 00:00:00.000' AS DateTime), NULL, NULL, NULL)
INSERT [dbo].[User] ([UserId], [UserFirstName], [UserLastName], [UserLogin], [Pswd], [EmailId], [IsApproved], [PswdQuestion], [PswdAnswer], [IsLockedOut], [LockedOutDate], [FailedLoginAttemptCount], [PasswordResetToken], [PasswordResetExpiration], [IsLoggedIn], [CreatedDate], [LastLoginDate], [IPAddress], [Deactivated]) VALUES (6, N'snot76wiDE5vVtCqkt2S5g==', N'JAeyijdC+jfSbZNMOWaguQ==', N'FHdPWldek7DDJ9l0Vfj4uw==', N'm0CWM7BsFfCfyf+MBUhf8A==', N'i8d2a/xZ0cU7/3gW5m3/Pz1kN/ypEbKAiubxsmQ22Iw=', 1, NULL, NULL, 0, NULL, 0, NULL, NULL, NULL, CAST(N'2016-07-28 00:00:00.000' AS DateTime), NULL, NULL, NULL)
SET IDENTITY_INSERT [dbo].[User] OFF

INSERT [dbo].[UserRole] ([UserId], [RoleId]) VALUES (1, 1)
INSERT [dbo].[UserRole] ([UserId], [RoleId]) VALUES (2, 3)
INSERT [dbo].[UserRole] ([UserId], [RoleId]) VALUES (3, 3)
INSERT [dbo].[UserRole] ([UserId], [RoleId]) VALUES (4, 3)
INSERT [dbo].[UserRole] ([UserId], [RoleId]) VALUES (5, 3)
INSERT [dbo].[UserRole] ([UserId], [RoleId]) VALUES (6, 3)

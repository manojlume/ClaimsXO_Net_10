----------------------------PAYFLEX Begins---------------------------------------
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




----------------------------PAYFLEX Ends---------------------------------------
----------------------------HQY Begins---------------------------------------
insert into WorkflowState values (1,'HQY','FeedsData',0,null)
insert into WorkflowState values (2,'HQY','FlagData',0,null)
insert into WorkflowState values (3,'HQY','ClaimsData',0,null)
insert into WorkflowState values (4,'HQY','CarrierData',0,null)
insert into WorkflowState values (5,'HQY','TransactionsData',0,null)
insert into WorkflowState values (6,'HQY','SubstantiatedTransactionsData',0,null)
insert into WorkflowState values (7,'HQY','EmployerReportData',0,null)
insert into WorkflowState values (8,'HQY','EmployerMatchingReportData',0,null)
insert into WorkflowState values (9,'HQY','ClaimsAuditReportData',0,null)
insert into WorkflowState values (10,'HQY','TransactionsAuditReportData',0,null)
insert into WorkflowState values (11,'HQY','DashboardData',0,null)
insert into WorkflowState values (12,'HQY','ChecksumData',0,null)
insert into WorkflowState values (13,'HQY','CompleteProcess',0,null)

								 

insert into [WorkflowMaxIdInserted] values ('HQY','Claim',0)
insert into [WorkflowMaxIdInserted] values ('HQY','ConsolidatedClaim',0)
insert into [WorkflowMaxIdInserted] values ('HQY','DebitCardTransaction',0)
insert into [WorkflowMaxIdInserted] values ('HQY','SubstantiatedTransaction',0)

/*Meta data for user related tables*/
-- Role Table 
SET IDENTITY_INSERT [dbo].[Role] ON 
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (1, N'vendor_cxc_admin', NULL)
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (2, N'tpa_HQY_admin', NULL)
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (3, N'tpa_HQY_user', NULL)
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




----------------------------HQY Ends---------------------------------------
----------------------------Clarity Begins---------------------------------------
insert into WorkflowState values (1,'Clarity','FeedsData',0,null)
insert into WorkflowState values (2,'Clarity','FlagData',0,null)
insert into WorkflowState values (3,'Clarity','ClaimsData',0,null)
insert into WorkflowState values (4,'Clarity','CarrierData',0,null)
insert into WorkflowState values (5,'Clarity','TransactionsData',0,null)
insert into WorkflowState values (6,'Clarity','SubstantiatedTransactionsData',0,null)
insert into WorkflowState values (7,'Clarity','EmployerReportData',0,null)
insert into WorkflowState values (8,'Clarity','EmployerMatchingReportData',0,null)
insert into WorkflowState values (9,'Clarity','ClaimsAuditReportData',0,null)
insert into WorkflowState values (10,'Clarity','TransactionsAuditReportData',0,null)
insert into WorkflowState values (11,'Clarity','DashboardData',0,null)
insert into WorkflowState values (12,'Clarity','ChecksumData',0,null)
insert into WorkflowState values (13,'Clarity','CompleteProcess',0,null)

								 

insert into [WorkflowMaxIdInserted] values ('Clarity','Claim',0)
insert into [WorkflowMaxIdInserted] values ('Clarity','ConsolidatedClaim',0)
insert into [WorkflowMaxIdInserted] values ('Clarity','DebitCardTransaction',0)
insert into [WorkflowMaxIdInserted] values ('Clarity','SubstantiatedTransaction',0)

/*Meta data for user related tables*/
-- Role Table 
SET IDENTITY_INSERT [dbo].[Role] ON 
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (1, N'vendor_cxc_admin', NULL)
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (2, N'tpa_clarity_admin', NULL)
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (3, N'tpa_clarity_user', NULL)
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




----------------------------Clarity Ends---------------------------------------


----------------------------HQYV5 Begins---------------------------------------
insert into WorkflowState values (1,'HQYV5','FeedsData',0,null)
insert into WorkflowState values (2,'HQYV5','FlagData',0,null)
insert into WorkflowState values (3,'HQYV5','ClaimsData',0,null)
insert into WorkflowState values (4,'HQYV5','CarrierData',0,null)
insert into WorkflowState values (5,'HQYV5','TransactionsData',0,null)
insert into WorkflowState values (6,'HQYV5','SubstantiatedTransactionsData',0,null)
insert into WorkflowState values (7,'HQYV5','EmployerReportData',0,null)
insert into WorkflowState values (8,'HQYV5','EmployerMatchingReportData',0,null)
insert into WorkflowState values (9,'HQYV5','ClaimsAuditReportData',0,null)
insert into WorkflowState values (10,'HQYV5','TransactionsAuditReportData',0,null)
insert into WorkflowState values (11,'HQYV5','DashboardData',0,null)
insert into WorkflowState values (12,'HQYV5','ChecksumData',0,null)
insert into WorkflowState values (13,'HQYV5','CompleteProcess',0,null)

								 

insert into [WorkflowMaxIdInserted] values ('HQYV5','Claim',0)
insert into [WorkflowMaxIdInserted] values ('HQYV5','ConsolidatedClaim',0)
insert into [WorkflowMaxIdInserted] values ('HQYV5','DebitCardTransaction',0)
insert into [WorkflowMaxIdInserted] values ('HQYV5','SubstantiatedTransaction',0)

/*Meta data for user related tables*/
-- Role Table 
SET IDENTITY_INSERT [dbo].[Role] ON 
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (1, N'vendor_cxc_admin', NULL)
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (2, N'tpa_HQYV5_admin', NULL)
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (3, N'tpa_HQYV5_user', NULL)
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




----------------------------HQYV5 Ends---------------------------------------


----------------------------TASCST Begins---------------------------------------
insert into WorkflowState values (1,'TASCST','FeedsData',0,null)
insert into WorkflowState values (2,'TASCST','FlagData',0,null)
insert into WorkflowState values (3,'TASCST','ClaimsData',0,null)
insert into WorkflowState values (4,'TASCST','CarrierData',0,null)
insert into WorkflowState values (5,'TASCST','TransactionsData',0,null)
insert into WorkflowState values (6,'TASCST','SubstantiatedTransactionsData',0,null)
insert into WorkflowState values (7,'TASCST','EmployerReportData',0,null)
insert into WorkflowState values (8,'TASCST','EmployerMatchingReportData',0,null)
insert into WorkflowState values (9,'TASCST','ClaimsAuditReportData',0,null)
insert into WorkflowState values (10,'TASCST','TransactionsAuditReportData',0,null)
insert into WorkflowState values (11,'TASCST','DashboardData',0,null)
insert into WorkflowState values (12,'TASCST','ChecksumData',0,null)
insert into WorkflowState values (13,'TASCST','CompleteProcess',0,null)

								 

insert into [WorkflowMaxIdInserted] values ('TASCST','Claim',0)
insert into [WorkflowMaxIdInserted] values ('TASCST','ConsolidatedClaim',0)
insert into [WorkflowMaxIdInserted] values ('TASCST','DebitCardTransaction',0)
insert into [WorkflowMaxIdInserted] values ('TASCST','SubstantiatedTransaction',0)

/*Meta data for user related tables*/
-- Role Table 
SET IDENTITY_INSERT [dbo].[Role] ON 
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (1, N'vendor_cxc_admin', NULL)
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (2, N'tpa_TASCST_admin', NULL)
INSERT [dbo].[Role] ([RoleId], [RoleName], [Description]) VALUES (3, N'tpa_TASCST_user', NULL)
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




----------------------------TASCST Ends---------------------------------------
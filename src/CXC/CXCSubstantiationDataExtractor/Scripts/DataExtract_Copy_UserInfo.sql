SET QUOTED_IDENTIFIER ON
GO
 
delete from $(TODB).dbo.[UserRole]
delete from $(TODB).dbo.[User]
 
 
set identity_insert $(TODB).dbo.[User] on
insert into $(TODB).dbo.[User] 
(UserId, UserFirstName, UserLastName, UserLogin, Pswd, EmailId, IsApproved,	PswdQuestion, PswdAnswer, IsLockedOut, LockedOutDate, FailedLoginAttemptCount, PasswordResetToken, PasswordResetExpiration, IsLoggedIn, CreatedDate, LastLoginDate, IPAddress, Deactivated)
select UserId, UserFirstName, UserLastName, UserLogin, Pswd, EmailId, IsApproved,	PswdQuestion, PswdAnswer, IsLockedOut, LockedOutDate, FailedLoginAttemptCount, PasswordResetToken, PasswordResetExpiration, IsLoggedIn, CreatedDate, LastLoginDate, IPAddress, Deactivated
FROM $(FROMDB).dbo.[User] 
set identity_insert $(TODB).dbo.[User] off
GO


insert into $(TODB).dbo.[UserRole] 
(UserId, RoleId)
select UserId, RoleId
FROM $(FROMDB).dbo.[UserRole] 
GO   
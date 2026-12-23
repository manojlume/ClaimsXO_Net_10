SET QUOTED_IDENTIFIER ON
GO
 
delete from [UserRole]
delete from [User]  
 
 
set identity_insert [User] on
insert into [User] 
(UserId, UserFirstName, UserLastName, UserLogin, Pswd, EmailId, IsApproved,	PswdQuestion, PswdAnswer, IsLockedOut, LockedOutDate, FailedLoginAttemptCount, PasswordResetToken, PasswordResetExpiration, IsLoggedIn, CreatedDate, LastLoginDate, IPAddress, Deactivated)
select UserId, UserFirstName, UserLastName, UserLogin, Pswd, EmailId, IsApproved,	PswdQuestion, PswdAnswer, IsLockedOut, LockedOutDate, FailedLoginAttemptCount, PasswordResetToken, PasswordResetExpiration, IsLoggedIn, CreatedDate, LastLoginDate, IPAddress, Deactivated
FROM $(FROMDB).dbo.[User] 
set identity_insert [User] off
GO


insert into [UserRole] 
(UserId, RoleId)
select UserId, RoleId
FROM $(FROMDB).dbo.[UserRole] 
GO   
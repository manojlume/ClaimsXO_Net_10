alter table Client alter column RunOutDate datetime null
alter table client add GracePeriodEndDate datetime null
alter table Client add TPAStatus nvarchar(20) null;

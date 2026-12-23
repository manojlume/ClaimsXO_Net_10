alter table Eligibility add TargetSystem nvarchar(10) null;
alter table Eligibility add PlanName nvarchar(100) null;
alter table Eligibility add PlanPeriod nvarchar(100) null;
alter table Eligibility alter column EmployerName nvarchar(150) null;
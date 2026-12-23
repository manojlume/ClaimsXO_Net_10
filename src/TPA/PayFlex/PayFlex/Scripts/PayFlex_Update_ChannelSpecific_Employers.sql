update Eligibility set PlanType='CHANSPEC'
where tpaid='PayFlex'
and FilterType='Substantiation'
and PlanType is null
and exists  (select 1 from EmployerRule er
where er.TPAId=Eligibility.TPAId
and er.TPAEmployerId =Eligibility.GroupId
and er.RuleName='ChannelSpecific'
and er.RuleValue='Y'
)
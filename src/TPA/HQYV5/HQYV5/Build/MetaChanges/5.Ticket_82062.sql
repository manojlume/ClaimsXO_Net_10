
-- Changing file name pattern for HQYv5 channel specific filter file
update LifeCycle
set Pattern = 'HQYV5_ChannelOnlyFilter_*.psv'
where CycleId = 'HQYV5_ChannelSpecificFilterIns'
and Pattern = 'HQYV5_EMPLOYER_CHANNEL_ONLY_MATCH_*.txt'

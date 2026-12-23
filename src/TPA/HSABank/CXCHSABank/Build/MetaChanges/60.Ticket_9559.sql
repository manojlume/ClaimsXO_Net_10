--removing all monitors for CollHlth

delete from monitor
where tpaid = 'HSAB'
and carrierid = 'CollHlth'
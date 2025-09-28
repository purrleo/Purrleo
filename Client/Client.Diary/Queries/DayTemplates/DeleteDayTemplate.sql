delete from PurrDayTemplates where DtpId = $DtpId;
delete from PurrActivities where ActDtpId = $DtpId;
delete from PurrTasks where TasDtpId = $DtpId;

update PurrWeekdays
set		WdyDtpId = null
where	WdyDtpId = $DtpId;
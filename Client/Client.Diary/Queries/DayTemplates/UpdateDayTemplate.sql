update	PurrDayTemplates
set		DtpLmDate = $sysdate,
		DtpDesc = $DtpDesc
where	DtpId = $DtpId;

update PurrWeekdays
set		WdyLmDate = $sysdate,
		WdyDtpId = $DtpId
where	substr($Weekdays, WdyNo, 1) = 'Y'
and		(WdyDtpId != $DtpId or WdyDtpId is null);

update PurrWeekdays
set		WdyLmDate = $sysdate,
		WdyDtpId = null
where	substr($Weekdays, WdyNo, 1) != 'Y'
and		WdyDtpId = $DtpId;
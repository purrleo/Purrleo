select	DtpId,
		DtpLmDate,
		DtpDesc,
		(select		group_concat((case when WdyDtpId = DtpId then 'Y' else 'N' end), '')
		 from		PurrWeekdays
		 order by	WdyNo) as Weekdays
from	PurrDayTemplates
where	DtpId = $DtpId;
select	DtpId,
		DtpLmDate,
		DtpDesc,
		(select		group_concat((case when SubWeekdays.WdyDtpId = DtpId then 'Y' else 'N' end), '')
		 from		PurrWeekdays SubWeekdays
		 order by	SubWeekdays.WdyNo) as Weekdays
from	PurrDayTemplates
join	PurrWeekdays JoinWeekdays on JoinWeekdays.WdyDtpId = DtpId
where	JoinWeekdays.WdyNo = $WdyNo;
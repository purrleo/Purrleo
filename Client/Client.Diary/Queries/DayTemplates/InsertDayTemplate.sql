insert into PurrDayTemplates
(
	DtpLmDate,
	DtpDesc
)
values
(
	$sysdate,
	$DtpDesc
);

update PurrWeekdays
set		WdyLmDate = $sysdate,
		WdyDtpId = last_insert_rowid()
where	substr($Weekdays, WdyNo, 1) = 'Y';

select last_insert_rowid() as DtpId;
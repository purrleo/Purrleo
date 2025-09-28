insert into PurrDayEntries
(
	DyeLmDate,
	DyeDate
)
select	$sysdate,
		$DyeDate
where	not exists (select	1
					from	PurrDayEntries
					where	DyeDate = $DyeDate);

select last_insert_rowid() as DyeId;
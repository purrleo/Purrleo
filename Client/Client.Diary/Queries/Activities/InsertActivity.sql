insert into PurrActivities
(
	ActLmDate,
	ActSDesc,
	ActDesc,
	ActBegin,
	ActEnd,
	ActAtyId,
	ActDyeId,
	ActDtpId
)
values
(
	$sysdate,
	$ActSDesc,
	$ActDesc,
	$ActBegin,
	$ActEnd,
	(select AtyId from PurrActivityTypes where AtyNo = $AtyNo),
	$ActDyeId,
	$ActDtpId
);
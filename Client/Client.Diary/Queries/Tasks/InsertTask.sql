insert	into PurrTasks
(
	TasLmDate,
	TasDesc,
	TasDone,
	TasTtyId,
	TasTprId,
	TasDyeId,
	TasDtpId
)
values
(
	$sysdate,
	$TasDesc,
	$TasDone,
	(select TtyId from PurrTaskTypes where TtyNo = $TtyNo),
	(select TprId from PurrTaskPriorities where TprNo = $TprNo),
	 $TasDyeId,
	 $TasDtpId
);
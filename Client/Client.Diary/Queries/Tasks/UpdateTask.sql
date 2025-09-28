update	PurrTasks
set		TasLmDate = $sysdate,
		TasDesc = $TasDesc,
		TasDone = $TasDone,
		TasTtyId = (select TtyId from PurrTaskTypes where TtyNo = $TtyNo),
		TasTprId = (select TprId from PurrTaskPriorities where TprNo = $TprNo)
where	TasId = $TasId;
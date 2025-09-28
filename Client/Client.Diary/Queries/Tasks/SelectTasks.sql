select		TasId,
			TasLmDate,
			TasDesc,
			TasDone,
			TtyNo,
			TprNo
from		PurrTasks
join		PurrTaskTypes			on	TtyId = TasTtyId
join		PurrTaskPriorities		on	TprId = TasTprId
where		($TasDyeId is null or TasDyeId = $TasDyeId)
and			($TasDtpId is null or TasDtpId = $TasDtpId);
select	GoaId,
		GoaLmDate,
		GoaDesc,
		GoaAmount,
		GoaQuantity,
		GoaBDate,
		GoaEDate,
		GtyNo
from	PurrGoals
join	PurrGoalTypes on GtyId = GoaGtyId
where	GoaId = $GoaId;
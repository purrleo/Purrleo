update PurrGoals
set		GoaLmDate = $sysdate,
		GoaDesc = $GoaDesc,
		GoaAmount = $GoaAmount,
		GoaQuantity = $GoaQuantity,
		GoaBDate = $GoaBDate,
		GoaEDate = $GoaEDate,
		GoaGtyId = (select	GtyId
					from	PurrGoalTypes
					where	GtyNo = $GtyNo)
where	GoaId = $GoaId;
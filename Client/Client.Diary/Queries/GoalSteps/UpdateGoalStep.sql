update PurrGoalSteps
set		GosLmDate = $sysdate,
		GosQuantity = $GosQuantity
where	GosId = $GosId;
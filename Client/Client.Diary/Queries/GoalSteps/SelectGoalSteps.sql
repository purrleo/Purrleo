select	GosId,
		GosLmDate,
		GosQuantity,
		GosDate
from	PurrGoalSteps
where	GosGoaId = $GosGoaId;
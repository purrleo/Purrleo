select		ActId,
			ActLmDate,
			ActSDesc,
			ActDesc,
			ActBegin,
			ActEnd,
			AtyNo
from		PurrActivities
join		PurrActivityTypes	on	AtyId = ActAtyId
where		($ActDyeId is null or ActDyeId = $ActDyeId)
and			($ActDtpId is null or ActDtpId = $ActDtpId)
order by	ActBegin;
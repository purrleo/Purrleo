update	PurrActivities
set		ActLmDate = $sysdate,
		ActSDesc = $ActSDesc,
		ActDesc = $ActDesc,
		ActBegin = $ActBegin,
		ActEnd = $ActEnd,
		ActAtyId = (select AtyId from PurrActivityTypes where AtyNo = $AtyNo)
where	ActId = $ActId;
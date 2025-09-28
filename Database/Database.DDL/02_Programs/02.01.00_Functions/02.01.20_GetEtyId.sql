use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.20_GetEtyId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											20.07.2024	--
-- Description:														--
-- Get the EventType Id from a given key (EtySDesc). 				--
-- -------------------------------------------------------------------
create function GetEtyId(pEtySDesc varchar(20), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult	int;

	-- Select EventType!
	select	max(EtyId)
	into	vResult
	from	PurrEventTypes
	where	EtySDesc = pEtySDesc;

	-- If not found throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('Eventtype SDesc "', pEtySDesc, '" could not be matched to any event type!'));
	end if;

	-- Return Result!
	return (vResult);
end;
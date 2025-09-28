use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.19_GetEscId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											20.07.2024	--
-- Description:														--
-- Get the EventScope Id from a given table name. 					--
-- -------------------------------------------------------------------
create function GetEscId(pEscTabName varchar(20), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult int;

	-- Select DetailScope!
	select	max(EscId)
	into	vResult
	from	PurrEventScopes
	where	EscTabName = pEscTabName;

	-- If not found then throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('Eventscope TabName "', pEscTabName, '" could not be matched to any event scope!'));
	end if;

	-- Return Result!
	return (vResult);
end;
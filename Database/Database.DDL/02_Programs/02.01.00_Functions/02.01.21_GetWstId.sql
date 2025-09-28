use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.21_GetWstId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											26.08.2024	--
-- Description:														--
-- Get the WebSessionType Id from a given key (WstSDesc).			--
-- -------------------------------------------------------------------
create function GetWstId(pWstSDesc varchar(20), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult	int;

	-- Select WebSessionType!
	select	max(WstId)
	into	vResult
	from	PurrWebSessionTypes
	where	WstSDesc = pWstSDesc;

	-- If not found throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('SDesc "', pWstSDesc, '" could not be matched to any websession type!'));
	end if;

	-- Return Result!
	return (vResult);
end;
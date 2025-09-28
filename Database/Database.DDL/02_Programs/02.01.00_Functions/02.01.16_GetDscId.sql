use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.16_GetDscId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											20.07.2024	--
-- Description:														--
-- Get the DetailScope Id from a given table name. 					--
-- -------------------------------------------------------------------
create function GetDscId(pDscTabName varchar(20), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult int;

	-- Select DetailScope!
	select	max(DscId)
	into	vResult
	from	PurrDetailScopes
	where	DscTabName = pDscTabName;

	-- If not found then throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('Detailscope TabName "', pDscTabName, '" could not be matched to any detail scope!'));
	end if;

	-- Return Result!
	return (vResult);
end;
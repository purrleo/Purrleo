use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.17_GetDtgId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											22.07.2024	--
-- Description:														--
-- Get the DetailTypeGroup Id from a given key (DtgSDesc). 			--
-- -------------------------------------------------------------------
create function GetDtgId(pDtgSDesc varchar(20), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult	int;

	-- Select DetailType!
	select	max(DtgId)
	into	vResult
	from	PurrDetailTypeGroups
	where	DtgSDesc = pDtgSDesc;

	-- If not found throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('Detailtypegroup SDesc "', pDtgSDesc, '" could not be matched to any detail type group!'));
	end if;

	-- Return Result!
	return (vResult);
end;
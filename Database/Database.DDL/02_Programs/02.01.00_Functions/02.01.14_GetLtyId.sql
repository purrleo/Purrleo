use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.14_GetLtyId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											20.07.2024	--
-- Description:														--
-- Get the LogType Id from a given key. 							--
-- -------------------------------------------------------------------
create function GetLtyId(pLtySDesc varchar(20), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult	int;

	-- Select FileType!
	select	max(LtyId)
	into	vResult
	from	PurrLogTypes
	where	LtySDesc = pLtySDesc;

	-- If not found throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('Logtype key "', pLtySDesc, '" could not be matched to any log type!'));
	end if;

	-- Return Result!
	return (vResult);
end;
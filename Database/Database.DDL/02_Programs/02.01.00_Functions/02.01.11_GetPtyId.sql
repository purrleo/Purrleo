use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.11_GetPtyId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											21.07.2024	--
-- Description:														--
-- Get the ProfileType Id from a given key (PtySDesc). 				--
-- -------------------------------------------------------------------
create function GetPtyId(pPtySDesc varchar(20), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult	int;

	-- Select DetailType!
	select	max(PtyId)
	into	vResult
	from	PurrProfileTypes
	where	PtySDesc = pPtySDesc;

	-- If not found throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('Profiletype SDesc "', pPtySDesc, '" could not be matched to any profile type!'));
	end if;

	-- Return Result!
	return (vResult);
end;
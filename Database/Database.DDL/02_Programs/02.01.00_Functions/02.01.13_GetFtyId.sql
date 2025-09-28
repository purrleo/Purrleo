use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.13_GetFtyId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											30.06.2024	--
-- Description:														--
-- Get the Filetype Id from a given key. 							--
-- -------------------------------------------------------------------
create function GetFtyId(pFtyKey varchar(20), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult	int;

	-- Select FileType!
	select	max(FtyId)
	into	vResult
	from	PurrFileTypes
	where	FtyKey = pFtyKey;

	-- If not found throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('Filetype key "', pFtyKey, '" could not be matched to any filetype!'));
	end if;

	-- Return Result!
	return (vResult);
end;
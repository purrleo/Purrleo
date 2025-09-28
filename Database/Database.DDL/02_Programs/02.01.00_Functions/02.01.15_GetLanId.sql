use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.15_GetLanId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											26.07.2024	--
-- Description:														--
-- Get the Language Id from a given code. 							--
-- -------------------------------------------------------------------
create function GetLanId(pLanCode varchar(20), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult	int;

	-- Select FileType!
	select	max(LanId)
	into	vResult
	from	PurrLanguages
	where	LanCode = pLanCode;

	-- If not found throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('Lanugage code "', pLanCode, '" could not be matched to any language!'));
	end if;

	-- Return Result!
	return (vResult);
end;
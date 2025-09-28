use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.18_GetDtpId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											21.07.2024	--
-- Description:														--
-- Get the DetailType Id from a given key (DtpSDesc). 				--
-- -------------------------------------------------------------------
create function GetDtpId(pDtpSDesc varchar(20), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult	int;

	-- Select DetailType!
	select	max(DtpId)
	into	vResult
	from	PurrDetailTypes
	where	DtpSDesc = pDtpSDesc;

	-- If not found throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('Detailtype SDesc "', pDtpSDesc, '" could not be matched to any detail type!'));
	end if;

	-- Return Result!
	return (vResult);
end;
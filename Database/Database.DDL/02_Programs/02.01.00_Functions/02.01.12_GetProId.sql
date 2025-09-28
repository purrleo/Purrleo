use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.12_GetProId.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											30.06.2024	--
-- Description:														--
-- Get the Profile Id for given email. 								--
-- -------------------------------------------------------------------
create function GetProId(pProEmail varchar(200), pRaiseNotFound varchar(1)) returns int
begin
	-- Variables
	declare vResult int;

	-- Select Profile!
	select	max(ProId)
	into	vResult
	from	PurrProfiles
	where	ProEmail = pProEmail;

	-- If not found throw exception?
	if vResult is null and ifnull(pRaiseNotFound, 'Y') != 'N' then
		call ThrowError(concat('Email "',pProEmail,'" could not be matched to any existing profile!'));
	end if;

	-- Return Result!
	return (vResult);
end;
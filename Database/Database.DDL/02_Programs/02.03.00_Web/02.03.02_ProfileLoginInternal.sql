use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.01_ProfileLoginInternal.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											27.06.2024	--
-- Description:														--
-- Login a profile using an input json, returning a boolean result	--
-- for internal usage.                                              --
-- -------------------------------------------------------------------
create function ProfileLoginInternal (
    pUsername   varchar(200),
    pPassword   varchar(200)
)
returns boolean
begin
    -- Variablen
	declare vMatched int;

	-- Select Profile
    select	count(*)
    into	vMatched
    from	PurrProfiles
    where	ProEmail = pUsername
    and		ProPassword = pPassword
    and     ProActive = 'Y'
    and		ProDeleted is null
    and		current_timestamp() between ProBDate and ProEDate;
    
    -- Return Result
    return (vMatched = 1);
end;
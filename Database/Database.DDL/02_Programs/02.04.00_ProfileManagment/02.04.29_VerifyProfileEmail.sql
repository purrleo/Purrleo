use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.29_VerifyProfileEmail.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											29.06.2024	--
-- Description:														--
-- Verify a given profiles (ProId) email by using an active	email	--
-- action.															--
-- -------------------------------------------------------------------
create procedure VerifyProfileEmail(in pInput longtext, out pOutput longtext)
begin	
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002429';
    declare FILE_VERSION	varchar(100)	default '1.0.0';

	-- Variables
    declare vErrorLevel		int;
	declare vErrm			varchar(4000);
	declare vPfaId			int;
	declare vPfaValueC		varchar(200);

	-- Exception
    declare exit handler for sqlexception
	begin
        get diagnostics condition 1 vErrm = message_text;
        call HandleError(PROGRAM_NAME,vErrorLevel,vErrm,'Y','Y');
	end;

	-- Main Block
	main_block:
	begin
		-- Variables
		declare vProId			int;
		declare vActionKey		varchar(200);

		set vErrorLevel := 100000;
		-- Read Json!
		set vActionKey		:= json_unquote(json_extract(pInput, '$.ACTIONKEY'));

        set vErrorLevel := 200001;
		-- Select ProfileAction!
        select  PfaId, PfaProId, PfaValueC
        into    vPfaId, vProId, vPfaValueC
        from    PurrProfileActions
        join    PurrProfileActionTypes  on (PatId = PfaPatId and PatSDesc = 'EMAIL_ACTION')
        where   PfaActionKey = vActionKey
        and     current_timestamp() < PfaEDate;

        set vErrorLevel := 200002;
        -- ProfileAction exists?
        if (vPfaId is null) or (vProId is null) or (vPfaValueC is null) then
            set pOutput := json_set('{}', '$.STATE', 'ERROR');
            leave main_block;
        end if;

		set vErrorLevel := 300001;
		-- Set Email!
		update	PurrProfiles
		set		ProLmDate	= current_timestamp(),
				ProEmail	= vPfaValueC,
				ProActive	= 'Y'
        where   ProId       = vProId;

		set vErrorLevel := 300002;
		-- Close Action!
        update  PurrProfileActions
        set     PfaLmDate   = current_timestamp(),
                PfaEDate    = current_timestamp()
        where   PfaProId       = vProId;

		set vErrorLevel := 399999;
		-- Commit!
		commit;

        set vErrorLevel := 999999;
        -- Set Result!
        set pOutput := '{}';
        set pOutput := json_set(pOutput, '$.STATE', 'OK');
        set pOutput := json_set(pOutput, '$.PROID', vProId);
	end;
end;
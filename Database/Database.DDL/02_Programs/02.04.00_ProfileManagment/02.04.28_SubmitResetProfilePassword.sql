use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.28_SubmitResetProfilePassword.sql						    --
-- -------------------------------------------------------------------
-- © Purrleo											29.06.2024	--
-- Description:														--
-- Reset a profiles (ProId) password using an active reset action.  --
-- -------------------------------------------------------------------
create procedure SubmitResetProfilePassword(in pInput longtext, out pOutput longtext)
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)     default 'PURR002428';
    declare FILE_VERSION	varchar(100)    default '1.0.0';

	-- Variables
    declare vErrorLevel		int;
    declare vErrm			varchar(4000);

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
		declare vActionKey		varchar(100);
		declare vNewPassword	varchar(200);
        declare vPfaId          int;

		set vErrorLevel := 100000;
		-- Read Json!
		set vActionKey		:= json_unquote(json_extract(pInput, '$.ACTIONKEY'));
		set vNewPassword    := json_unquote(json_extract(pInput, '$.PWD'));

        set vErrorLevel := 200001;
        -- Select ProfileAction!
        select  max(PfaId), max(PfaProId)
        into    vPfaId, vProId
        from    PurrProfileActions
        join    PurrProfileActionTypes  on (PatId = PfaPatId and PatSDesc = 'RESET_ACTION')
        where   PfaActionKey = vActionKey
        and     current_timestamp() < PfaEDate;

		set vErrorLevel := 200002;
        -- ProfileAction exists?
        if (vPfaId is null) or (vProId is null) then
            set pOutput := json_set('{}', '$.STATE', 'ERROR');
            leave main_block;
        end if;

        set vErrorLevel := 300001;
        -- Reset Password!
        update  PurrProfiles
        set     ProLmDate = current_timestamp(),
                ProPassword = vNewPassword
        where   ProId = vProId;

        set vErrorLevel := 300002;
        -- Close Action!
        update  PurrProfileActions
        set     PfaLmDate = current_timestamp(),
                PfaEDate = current_timestamp()
        where   PfaId = vPfaId;

        set vErrorLevel := 399999;
        -- Commit!
        commit;

        set vErrorLevel := 400000;
        -- Set Result!
        set pOutput := '{}';
        set pOutput := json_set(pOutput, '$.STATE', 'OK');
        set pOutput := json_set(pOutput, '$.PROID', vProId);
	end;

    set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;
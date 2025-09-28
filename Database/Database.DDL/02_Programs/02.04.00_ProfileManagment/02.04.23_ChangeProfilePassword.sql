use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.23_ChangeProfilePassword.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											29.06.2024	--
-- Description:														--
-- Change the password of a given profile (ProEmail).				--
-- -------------------------------------------------------------------
create procedure ChangeProfilePassword(in pInput longtext, out pOutput longtext)
begin
	-- Constants
	declare PROGRAM_NAME varchar(10)    default 'PURR002423';
    declare FILE_VERSION varchar(100)   default '1.0.0';

	-- Variables
    declare vErrorLevel int;
    declare vErrm		varchar(4000);

	-- Exception
    declare exit handler for sqlexception
    begin
        get diagnostics condition 1 vErrm = message_text;
        call HandleError(PROGRAM_NAME,vErrorLevel,vErrm,'Y','Y');
    end;

    -- Main Block!
    main_block:
    begin
        -- Variables
		declare	vProId		    int;
		declare vLoginState	    varchar(20);
        declare vNewPassword    varchar(200);

        set vErrorLevel := 100000;
		-- Login!
		call LoginInternal(pInput,vProId,vLoginState);

		set vErrorLevel := 100001;
		-- Check Login State!
		if ifnull(vLoginState, 'ERROR') != 'OK' or vProId is null then
			set pOutput := json_set('{}', '$.STATE', vLoginState);
			leave main_block;
		end if;

        set vErrorLevel := 200001;
        -- Read Json
        set vNewPassword := json_unquote(json_extract(pInput, '$.PWD'));

        set vErrorLevel := 300001;
        -- Update Profile!
        update  PurrProfiles
        set     ProLmDate = current_timestamp(),
                ProPassword = vNewPassword
        where   ProId = vProId;

        set vErrorLevel := 399999;
        -- Commit!
        commit;

        set vErrorLevel := 400000;
        -- Set Result!
        set pOutput := json_set('{}', '$.STATE', 'OK');
    end;

    set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;
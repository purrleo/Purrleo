use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.21_DeleteProfile.sql									    --
-- -------------------------------------------------------------------
-- © Purrleo											27.06.2024	--
-- Description:														--
-- Delete a profile and create the corresponding profile action     --
-- from an input json returning the Success-State (OK/ERROR).       --
-- -------------------------------------------------------------------
create procedure DeleteProfile(in pInput longtext, out pOutput longtext)
begin
	-- Constants
	declare PROGRAM_NAME    varchar(10)     default 'PURR002421';
    declare FILE_VERSION    varchar(100)    default '1.0.0';

    -- Variables
    declare vErrorLevel     int;
    declare vErrm           varchar(4000);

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
		declare	vProId		int;
		declare vLoginState	varchar(20);
        declare vActionKey  varchar(32);

		set vErrorLevel := 100000;
		-- Login!
		call LoginInternal(pInput,vProId,vLoginState);

		set vErrorLevel := 100001;
		-- Check Login State!
		if ifnull(vLoginState, 'ERROR') != 'OK' or vProId is null then
			set pOutput := json_set('{}', '$.STATE', vLoginState);
			leave main_block;
		end if;

        set vErrorLevel := 300001;
        -- Update Profile!
        update  PurrProfiles
        set     ProLmDate = current_timestamp(),
                ProDeleted = current_timestamp(),
                ProEDate = current_timestamp()
        where   ProId = vProId;

        set vErrorLevel := 300002;
        -- Create Restore Action!
        call CreateProfileAction(vProId,'RESTORE_ACTION',null,null,null,'N',vActionKey);

        set vErrorLevel := 399999;
        -- Commit!
        commit;

        set vErrorLevel := 400000;
        -- Set Result
        set pOutput := '{}';
        set pOutput := json_set(pOutput, '$.STATE', 'OK');
        set pOutput  := json_set(pOutput, '$.ACTIONKEY', vActionKey);
    end;

    set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;
use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.22_ChangeProfileEmail.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											29.06.2024	--
-- Description:														--
-- Setup the change of a profiles email by creating an email action --
-- for the given profile (ProEmail).                                --
-- -------------------------------------------------------------------
create procedure ChangeProfileEmail(in pInput longtext, out pOutput longtext)
begin
    -- Constants
	declare PROGRAM_NAME    varchar(10)     default 'PURR002422';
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

    -- Main Block!
    main_block:
    begin
        -- Variables
		declare	vProId		int;
		declare vLoginState	varchar(20);
        declare vCnt        int;
        declare vNewEmail   varchar(200);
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

        set vErrorLevel := 200001;
        -- Read Json
        set vNewEmail := json_unquote(json_extract(pInput, '$.PFAVALUEC'));

        set vErrorLevel := 200002;
        -- Is the Email currently being used by another profile?
        select  sum(sCount)
        into    vCnt
        from (
            -- Are there profiles with the same email?
            select  count(*) as sCount
            from    PurrProfiles
            where   ProEmail = vNewEmail
            union all
            -- Are there active profiles with an outstanding email action having the same value?
            select  count(*)
            from    PurrProfiles
            join    PurrProfileActions      on (PfaProId = ProId and PfaValueC != ProEmail and PfaEDate >= current_timestamp())
            join    PurrProfileActionTypes  on (PatId = PfaPatId and PatSDesc = 'EMAIL_ACTION')
            where   PfaValueC = vNewEmail
        ) as sMatch;

        set vErrorLevel := 300001;
        -- Create Email Action!
        call CreateProfileAction(vProId,'EMAIL_ACTION',vNewEmail,null,null,'N',vActionKey);

        set vErrorLevel := 399999;
        -- Commit
	    commit;

        set vErrorLevel := 400000;
        -- Set Result
        set pOutput := '{}';
        set pOutput := json_set(pOutput, '$.STATE', 'OK');
        set pOutput := json_set(pOutput, '$.PROID', vProId);
        set pOutput  := json_set(pOutput, '$.ACTIONKEY', vActionKey);
    end;

    set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;
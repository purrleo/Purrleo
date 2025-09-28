use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.25_GetProfileData.sql										--
-- -------------------------------------------------------------------
-- © Purrleo											29.06.2024	--
-- Description:														--
-- Get a given profiles (ProEmail) credential data in json		    --
-- format.															--
-- -------------------------------------------------------------------
create procedure GetProfileData(in pInput longtext, out pOutput longtext)
begin
    -- Constants
    declare PROGRAM_NAME    varchar(10)     default 'PURR002425';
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
        declare vEmail      varchar(200);
        declare vName1      varchar(200);
        declare vName2      varchar(200);
        declare vName3      varchar(200);
        declare vBorn       varchar(19);
        declare vLanCode    varchar(20);
        declare vPtySDesc   varchar(20);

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
        -- Select Data
        select  ProEmail,
                ProName1,
                ProName2,
                date_format(ProBorn,'%Y-%m-%dT%H:%i:%s'),
                LanCode,
                PtySDesc
        into    vEmail,
                vName1,
                vName2,
                vBorn,
                vLanCode,
                vPtySDesc
        from    PurrProfiles
        join    PurrLanguages       on (LanId = ProLanId)
        join    PurrProfileTypes    on (PtyId = ProPtyId)
        where   ProId = vProId;

        set vErrorLevel := 200002;
        -- Write Json Result
        set pOutput := '{}';
        set pOutput := json_set(pOutput, '$.USE', vEmail);
        set pOutput := json_set(pOutput, '$.PRONAME1', vName1);
        set pOutput := json_set(pOutput, '$.PRONAME2', vName2);
        set pOutput := json_set(pOutput, '$.PROBORN', vBorn);
        set pOutput := json_set(pOutput, '$.LANCODE', vLanCode);
        set pOutput := json_set(pOutput, '$.PTYSDESC', vPtySDesc);
        set pOutput := json_set(pOutput, '$.STATE', 'OK');
    end;

    set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;
use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.24_UpdateProfileData.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											29.06.2024	--
-- Description:														--
-- Update a given profiles (ProEmail) credential data. 				--
-- -------------------------------------------------------------------
create procedure UpdateProfileData(in pInput longtext, out pOutput longtext)
begin
    -- Constants
	declare PROGRAM_NAME    varchar(10)     default 'PURR002424';
    declare FILE_VERSION    varchar(100)    default '1.0.0';

    -- Variables
    declare vErrorLevel     int;
    declare vErrm		    varchar(4000);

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
        declare vName1      varchar(200);
        declare vName2      varchar(200);
        declare vName3      varchar(200);
        declare vBorn       datetime;
        declare vLanCode    varchar(20);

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
        set vName1      := json_unquote(json_extract(pInput, '$.PRONAME1'));
        set vName2      := json_unquote(json_extract(pInput, '$.PRONAME2'));
        set vName3      := json_unquote(json_extract(pInput, '$.PRONAME3'));
        set vBorn       := str_to_date(json_unquote(json_extract(pInput, '$.PROBORN')), '%Y-%m-%dT%H:%i:%s');
        set vLanCode    := json_unquote(json_extract(pInput, '$.LANCODE'));

        set vErrorLevel := 300001;
        -- Update Profiles
        update  PurrProfiles
        set     ProLmDate = current_timestamp(),
                ProName1 = vName1,
                ProName2 = vName2,
                ProName3 = vName3,
                ProBorn = vBorn,
                ProLanId = GetLanId(vLanCode, 'Y')
        where   ProId = vProId;

        set vErrorLevel := 399999;
        -- Commit
        commit;

        set vErrorLevel := 400000;
        -- Set result!
        set pOutput := json_set('{}', '$.STATE', 'OK');
    end;

    set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;
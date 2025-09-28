use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.20_CreateProfile.sql									    --
-- -------------------------------------------------------------------
-- © Purrleo											27.06.2024	--
-- Description:														--
-- Create a profile and create the corresponding profile action     --
-- from an input json returning the Success-State (OK/ERROR) and    --
-- the profiles id if OK in a output json.                          --
-- -------------------------------------------------------------------
create procedure CreateProfile(in pInput longtext, out pOutput longtext)
begin
    -- Constants
	declare PROGRAM_NAME    varchar(10)     default 'PURR002420';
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
        declare vProId      int;
        declare vCnt        int;
        declare vLanId      int;
        declare vPtyId      int;
        declare vEmail      varchar(200);
        declare vPassword   varchar(200);
        declare vName1      varchar(200);
        declare vName2      varchar(200);
        declare vName3      varchar(200);
        declare vBorn       datetime;
        declare vLanCode    varchar(20);
        declare vActionKey  varchar(32);

        set vErrorLevel := 100000;
        -- Read Json!
        set vLanId      := GetLanId(json_unquote(json_extract(pInput, '$.LANCODE')),'Y');
        set vPtyId      := GetPtyId(json_unquote(json_extract(pInput, '$.PTYSDESC')),'Y');
        set vEmail      := json_unquote(json_extract(pInput, '$.USE'));
        set vPassword   := json_unquote(json_extract(pInput, '$.PWD'));
        set vName1      := json_unquote(json_extract(pInput, '$.PRONAME1'));
        set vName2      := json_unquote(json_extract(pInput, '$.PRONAME2'));
        set vName3      := json_unquote(json_extract(pInput, '$.PRONAME3'));
        set vBorn       := str_to_date(json_unquote(json_extract(pInput, '$.PROBORN')), '%Y-%m-%dT%H:%i:%s');

        set vErrorLevel := 200001;
        -- Is the Email currently being used by another profile?
        select  sum(sCount)
        into    vCnt
        from (
            -- Are there active profiles with the same email?
            select  count(*) as sCount
            from    PurrProfiles
            where   ProEmail = vEmail
            and     ProActive = 'Y'
            union all
            -- Are there active profiles with an outstanding email action having the same value?
            select  count(*)
            from    PurrProfiles
            join    PurrProfileActions      on (PfaProId = ProId and PfaValueC != ProEmail and PfaEDate >= current_timestamp())
            join    PurrProfileActionTypes  on (PatId = PfaPatId and PatSDesc = 'EMAIL_ACTION')
            where   PfaValueC = vEmail
        ) as sMatch;

        set vErrorLevel := 200002;
        -- If so, leave the block!
        if vCnt > 0 then
            set pOutput := json_set('{}', '$.STATE', 'ERROR');
            leave main_block;
        end if;

        set vErrorLevel := 200003;
        -- Internal Check for Birthdate!
        if (vBorn not between date_sub(current_timestamp, interval 1800 month) and date_sub(current_timestamp, interval 216 month)) then
            set pOutput := json_set('{}', '$.STATE', 'ERROR');
            leave main_block;
        end if;

        set vErrorLevel := 300000;
        -- Insert Profile!
        insert_block:
        begin
            set vErrorLevel := 300001;
            -- Delete Inactive Profiles Actions!
            delete	from Purrleo.PurrProfileActions
            where	PfaProId in (select	ProId 
				                 from 	PurrProfiles
                                 where	ProEmail = vEmail
                                 and	ProActive = 'N');
    
            set vErrorLevel := 300002;
            -- Delete Inactive Profiles!
            delete 	from Purrleo.PurrProfiles
            where	ProEmail = vEmail
            and		ProActive = 'N';

            set vErrorLevel := 300003;
            -- Query Language!
            select  LanId
            into    vLanId
            from    PurrLanguages
            where   LanCode = vLanCode;

            set vErrorLevel := 300004;
	        -- Insert Profile!
            insert into Purrleo.PurrProfiles (ProLmDate,ProPtyId,ProBDate,ProEDate,ProEmail,ProPassword,ProName1,ProName2,ProName3,ProBorn,ProLanId,ProDeleted)
            values (current_timestamp(),vPtyId,MinDate(),MaxDate(),vEmail,vPassword,vName1,vName2,vName3,vBorn,vLanId,null);
            
            set vErrorLevel := 300005;
            -- Query Profile-Id!
            set vProId := last_insert_id();

            set vErrorLevel := 300006;
	        -- Insert ProfileAction!
            call CreateProfileAction(vProId,'EMAIL_ACTION',vEmail,null,null,'N',vActionKey);

            set vErrorLevel := 399999;
            -- Commit!
            commit;
	    end;

        set vErrorLevel := 400000;
        -- Set Result
        set pOutput := '{}';
        set pOutput := json_set(pOutput, '$.STATE', 'OK');
        set pOutput := json_set(pOutput, '$.PROID', vProId);
        set pOutput := json_set(pOutput, '$.ACTIONKEY', vActionKey);
	end;

    set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;
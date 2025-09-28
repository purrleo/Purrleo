use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.10_CreateProfileAction.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											29.06.2024	--
-- Description:														--
-- Create a profile action for given profile (ProId) and given type --
-- (PatSDesc).														--
-- -------------------------------------------------------------------
create procedure CreateProfileAction (
    in  pProId          int,
    in  pPatSDesc       varchar(20),
    in  pPfaValueC      varchar(4000),
    in  pPfaValueD      datetime,
    in  pPfaValueN      decimal(10,2),
    in  pCommit         varchar(1),
    out pActionKey      varchar(32)
)
begin
    -- Constants
	declare PROGRAM_NAME    varchar(10)     default 'PURR002410';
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
        declare vPatId          int;
        declare vPatTime        time;
        declare vPatUnique      varchar(1);

        set vErrorLevel := 100000;
        -- Select ProfileActionType
        select  PatId, PatTime, PatUnique
        into    vPatId, vPatTime, vPatUnique
        from    PurrProfileActionTypes
        where   PatSDesc = pPatSDesc;

        set vErrorLevel := 200000;
        -- Is the action unique per Profile?
        if vPatUnique = 'Y' then
            -- Close active actions!
            update  PurrProfileActions
            set     PfaLmDate = current_timestamp(),
                    PfaEDate = current_timestamp()
            where   PfaProId = pProId
            and     PfaPatId = vPatId
            and     PfaEDate >= current_timestamp();
        end if;

        set vErrorLevel := 300000;
        -- Generate Action Key!
        set pActionKey := GenerateNewGUID();

        set vErrorLevel := 400000;
        -- Insert ProfileAction
        insert into PurrProfileActions(PfaLmDate,PfaPatId,PfaProId,PfaEDate,PfaActionKey,PfaValueC,PfaValueD,PfaValueN)
        values (
            current_timestamp(),
            vPatId,
            pProId,
            AddTime(current_timestamp(),vPatTime),
            pActionKey,
            pPfaValueC,
            pPfaValueD,
            pPfaValueN
        );

        set vErrorLevel := 999999;
        -- Commit?
        if ifnull(pCommit, 'N') != 'N' then
            commit;
        end if;
    end;
end;
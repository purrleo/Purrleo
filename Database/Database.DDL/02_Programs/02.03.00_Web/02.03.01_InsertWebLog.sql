use Purrleo;
-- -------------------------------------------------------------------
-- 02.03.21_InsertWebLog.sql								        --
-- -------------------------------------------------------------------
-- © Purrleo											 03.11.2024 --
-- Description:														--
-- Insert a Weblog.                                                 --
-- -------------------------------------------------------------------
create procedure InsertWebLog (
    in  pAction varchar(1000),
    in  pData   longtext,
    in  pResult longtext
)
begin
	-- Constants
	declare PROGRAM_NAME    varchar(10)		default 'PURR002321';
	declare FILE_VERSION    varchar(100)	default '1.0.0';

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
        set vErrorLevel := 100000;
        -- Insert WebLog!
        insert into PurrWebLogs (WelAction,WelDate,WelData,WelResult)
        values (pAction,current_timestamp(),pData,pResult);
    end;
end;
use Purrleo;
-- -------------------------------------------------------------------
-- HandleError														--
-- -------------------------------------------------------------------
-- © Purrleo											26.06.2024	--
-- Description:														--
-- Handle an exception by performing nessairy DML operations and	--
-- logging.															--
-- -------------------------------------------------------------------
create procedure HandleError
(
	in pProgram		varchar(10),
	in pErrorLevel	int,
	in pMessage		varchar(4000),
	in pRollback	varchar(1),
	in pRaise		varchar(1)
)
begin
	-- Variables
	declare vErlId		int;
	declare vItoId		int;
	declare vMessage	varchar(4000);

	-- Build Error Message!
	set vMessage := concat (
		'User defined Exception raised: ', char(10),
		(case when pMessage is not null then concat(pMessage, char(10)) else '' end),
		'at ', pProgram, char(10),
		'at ', cast(pErrorLevel as char)
	);

	-- Select Internal Object!
	select	max(ItoId)
	into	vItoId
	from	PurrInternalObjects
	where	ItoSDesc = pProgram;

	-- Perform a rollback?
	if ifnull(pRollback, 'Y') != 'N' then
		rollback;
	end if;

	-- Insert ErrorLog!
	insert into PurrErrorLog (ErlLmDate,ErlItoId,ErlErrorLevel,ErlMessage,ErlNote)
	values (current_timestamp(),vItoId,pErrorLevel,vMessage,null);

	-- Get ErrorLog id!
	set vErlId := last_insert_id();

	-- Commit!
	commit;

	-- Rethrow handled exception?
	if ifnull(pRaise, 'Y') != 'N' then
		begin
			declare vRaisedMessage varchar(4000);
			set vRaisedMessage := concat(pProgram,',',cast(pErrorLevel as char),',',cast(vErlId as char),':',pMessage);
			set vRaisedMessage := substr(vRaisedMessage, 1, 128);
			signal sqlstate '45001' set message_text = vRaisedMessage;
		end;
	end if;
end;
use Purrleo;
-- -------------------------------------------------------------------
-- 02.05.10_GetProfileStoreInfo.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											30.06.2024	--
-- Description:														--
-- Get Information about all of a profiles stores.					--
-- -------------------------------------------------------------------
create procedure GetProfileStoreInfo(in pInput longtext, out pOutput longtext)
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002510';
    declare FILE_VERSION	varchar(100)	default '1.0.0';

	-- Variables
    declare vErrorLevel		int;
    declare vErrm			varchar(4000);

	-- Exception
    declare exit handler for sqlexception
    begin
		get diagnostics condition 1 vErrm = message_text;
		call HandleError (PROGRAM_NAME,vErrorLevel,vErrm,'Y','Y');
    end;

	set vErrorLevel := 100000;
	-- Main Block!
	get_block:
	begin
		-- Parameters
		declare vProId		int;
		declare vDtpId		int;
		declare vDone		boolean;

		-- Cursors
		declare cDet cursor for
			select	DetNo, DetLmDate, length(DetValueB), DtpSDesc, FtyKey
			from	PurrDetails
			join	PurrDetailTypes			on (DtpId = DetDtpId and (DtpId = vDtpId or vDtpId is null))
			join	PurrDetailTypeGroups	on (DtgId = DtpDtgId and DtgSDesc = 'PROFILE_STORES')
			join	PurrFileTypes			on (FtyId = DetFtyId)
			where	DetPK = vProId
			order	by DtpSDesc, DetNo;

		-- Continue Handler
		declare continue handler for not found
		begin
			set vDone := true;
		end;

		set vErrorLevel := 100100;
		-- Read Json!
		set vProId	:= GetProId(json_unquote(json_extract(pInput, '$.PROEMAIL')), 'Y');
		set vDtpId	:= GetDtpId(json_unquote(json_extract(pInput, '$.DTPSDESC')), 'Y');

		set vErrorLevel := 100150;
		-- Check DetailType-Group!
		if vDtpId is not null then
			begin
				-- Variables
				declare vDtgId		int;
				declare vDtpDtgId	int;
				-- Get PROFILE_STORES type group!
				set vDtgId := GetDtgId('PROFILE_STORES', 'Y');
				-- Select Types Groups!
				select	DtpDtgId
				into	vDtpDtgId
				from	PurrDetailTypes
				where	DtpId = vDtpId;
				-- If Types Groups doesnt mathc throw exception!
				if vDtpDtgId != vDtpId then
					call ThrowError(concat('Detailtype (DtpId=',cast(vDtpId as char),') does not have a valid type group (DtgId=',cast(vDtgId as char),')!'));
				end if;
			end;
		end if;

		set vErrorLevel := 100200;
		-- Initialize Result!
		set pOutput := json_set('{}', '$.STORES', json_array());

		set vErrorLevel := 100300;
		-- Open Cursor!
		open cDet;

		set vErrorLevel := 100400;
		-- Store Loop!
		store_loop:
		loop
			begin
				-- Variables
				declare vDetNo			int;
				declare vDetLmDate		datetime;
				declare vSize			int;
				declare vDtpSDesc		varchar(20);
				declare vFtyKey			varchar(20);

				set vErrorLevel := 100410;
				-- Fetch Row!
				fetch cDet into vDetNo, vDetLmDate, vSize, vDtpSDesc, vFtyKey;
			
				set vErrorLevel := 100420;
				-- If no data found, leave loop!
				if vDone then
					leave store_loop;
				end if;

				set vErrorLevel := 100430;
				-- Append store data to json array!
				set pOutput = json_array_append(pOutput, '$.STORES', json_object
				(
					'DETNO',		vDetNo,
					'DETLMDATE',	date_format(vDetLmDate,'%Y-%m-%dT%H:%i:%s'),
					'SIZE',			vSize,
					'DTPSDESC',		vDtpSDesc,
					'FTYKEY',		vFtyKey
				));
			end;
		end loop store_loop;

		set vErrorLevel := 100500;
		-- Close Cursor!
		close cDet;

		set vErrorLevel := 100600;
		-- Set Result!
		set pOutput := json_set(pOutput,'$.STATE','OK');
	end;

    set vErrorLevel := 999998;
    -- Create WebLog!
    call InsertWebLog(PROGRAM_NAME,pInput,pOutput);

    set vErrorLevel := 999999;
    -- Commit!
    commit;
end;
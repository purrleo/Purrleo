use Purrleo;
-- -------------------------------------------------------------------
-- 02.05.02_UploadProfileStore.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											30.06.2024	--
-- Description:														--
-- Upload a given profiles (ProEmail) store (StyKey/StNo).			--
-- -------------------------------------------------------------------
create procedure UploadProfileStore(inout pMetaData longtext, in pBody longblob)
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002502';
	declare FILE_VERSION	varchar(100)	default '1.0.0';

	-- Variables
	declare vErrorLevel		int;
	declare vErrm			varchar(4000);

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
		declare vProId				int;
		declare	vLoginState			varchar(20);
		declare vDtgId				int;
		declare vDtpId				int;
		declare vFtyId				int;
		declare vDetNo				int;
		declare vDtpAllowedFtyIds	varchar(1000);
		declare vDtpMaxAmount		int;
		declare	vDtpDtgId			int;

		set vErrorLevel := 100000;
		-- Login!
		call LoginInternal(pMetaData,vProId,vLoginState);		

		set vErrorLevel := 100001;
		-- Check Login State!
		if vLoginState != 'OK' then
			set pMetaData := json_set('{}', '$.STATE', vLoginState);
			leave main_block;
		end if;

		set vErrorLevel := 200001;
		-- Get Detail-Data!
		set vDtgId	:= GetDtgId('PROFILE_STORES', 'Y');
		set vProId	:= GetProId(json_unquote(json_extract(pMetaData, '$.PROEMAIL')), 'Y');
		set vFtyId	:= GetFtyId(json_unquote(json_extract(pMetaData, '$.FTYKEY')), 'Y');
		set vDetNo	:= nullif(json_unquote(json_extract(pMetaData, '$.DETNO')),'null');

		set vErrorLevel := 200002;
		-- Select DetailType
		select	DtpId,DtpDtgId,DtpMaxAmount,DtpAllowedFtyIds
		into	vDtpId,vDtpDtgId,vDtpMaxAmount,vDtpAllowedFtyIds
		from	PurrDetailTypes
		where	DtpSDesc = json_unquote(json_extract(pMetaData, '$.DTPSDESC'));
		
		set vErrorLevel := 300001;
		-- If Detailtypegroup not PROFILE_STORES throw exception!
		if vDtpDtgId != vDtgId then
			call ThrowError(concat('Detailtype (DtpId=',cast(vDtpId as char),') does not have a valid type group (DtgId=',cast(vDtgId as char),')!'));
		end if;

		set vErrorLevel := 300002;
		-- If Filetype not allowed for DetailType throw exception!
		if not IsInList(vDtpAllowedFtyIds, cast(vFtyId as char)) then
			call ThrowError(concat('Detailtype (DtpId=',cast(vDtpId as char),'does not allow the needed filetype (FtyId=',cast(vFtyId as char),')!'));
		end if;

		set vErrorLevel := 400000;
		-- Insert new store?
		if vDetNo is null then
			-- Insert Block
			insert_store_block:
			begin
				set vErrorLevel := 410001;
				-- Select new store number!
				select	count(*) + 1
				into	vDetNo
				from	PurrDetails
				where	DetPK = vProId
				and		DetDtpId = vDtpId;

				set vErrorLevel := 410002;
				-- Are there already the maximum amount of stores for the type and profile?
				if vDtpMaxAmount is not null and vDetNo > vDtpMaxAmount then
					set pMetaData := json_set('{}', '$.STATE', 'ERROR');
					leave main_block;
				end if;

				set vErrorLevel := 410003;
				-- Insert profile store!
				insert into PurrDetails (DetLmDate,DetBDate,DetEDate,DetDscId,DetDtpId,DetFtyId,DetNo,DetPK,DetValueC,DetValueN,DetValueD,DetValueT,DetValueB,DetValueLvvId)
				values (current_timestamp(),current_timestamp(),MaxDate(),GetDscId('PURRPROFILES','Y'),vDtpId,vFtyId,vDetNo,vProId,null,null,null,null,pBody,null);

				set vErrorLevel := 410004;
				-- Commit!
				commit;

				set vErrorLevel := 410005;
				-- Set Result!
				set pMetaData := json_set('{}', '$.STATE', 'OK');
			end;

		-- Update existing store!
		else
			set vErrorLevel := 420010;
			-- Update Store!
			update	PurrDetails
			set		DetLmDate = current_timestamp(),
					DetValueB = pBody,
					DetFtyId = vFtyId
			where	DetDtpId = vDtpId
			and		DetPK = vProId
			and		DetNo = vDetNo;

			set vErrorLevel := 420020;
			-- Was one store updated? -> Save and return success!
			if row_count() = 1 then
				commit;
				set pMetaData := json_set('{}', '$.STATE', 'OK');

			-- Was no store updated? -> Return error!
			elseif row_count() = 0 then
				set pMetaData := json_set('{}', '$.STATE', 'ERROR');

			-- Where multiple stores updated? -> Raise exception!
			else
				call ThrowError(concat('Multiple Stores found for ProId=',cast(vProId as char),';DtpId=',cast(vDtpId as char),';DetNo=',cast(vDetNo as char)));
			end if;
		end if;
	end;
end;
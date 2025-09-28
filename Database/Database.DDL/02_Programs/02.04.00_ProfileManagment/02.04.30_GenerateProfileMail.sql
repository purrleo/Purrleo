use Purrleo;
-- -------------------------------------------------------------------
-- 02.04.30_GenerateProfileMail.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											30.06.2024	--
-- Description:														--
-- Generate a mail for a given profile (ProId).						--
-- -------------------------------------------------------------------
create procedure GenerateProfileMail(in pInput longtext, out pOutput longtext)
begin
	-- Constants
	declare PROGRAM_NAME	varchar(10)		default 'PURR002430';
    declare FILE_VERSION	varchar(100)	default '1.0.0';

	-- Variables
	declare vErrorLevel 	int;
    declare vErrm 			varchar(4000);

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
		declare vProId			int;
		declare vMtyKey			varchar(20);
		declare vPatSDesc		varchar(20);
		declare vActionKey		varchar(32);
		declare	vReceiver		varchar(100);
		declare vSender			varchar(10);
		declare vSubject		varchar(200);
		declare vBody			text;
		declare vHtml			varchar(1);
		declare vPfaId			int;

		-- Mail Parameters
		declare vProEmail		varchar(200);
		declare vProName1		varchar(100);
		declare vProName2		varchar(100);
		declare vPfaValueC		varchar(4000);
		declare vPfaValueN		decimal(10,2);
		declare vPfaValueD		datetime;

		set vErrorLevel := 100100;
		-- Read Json
		set vProId			:= json_extract(pInput, '$.PROID');
		set vMtyKey			:= json_unquote(json_extract(pInput, '$.MTYKEY'));
		set vPatSDesc		:= json_unquote(json_extract(pInput, '$.PATSDESC'));
		set	vActionKey		:= json_unquote(json_extract(pInput, '$.ACTIONKEY'));

		set vErrorLevel := 100200;
		-- Select Mail
		select	MtyReceiver,MseKey,MaiSubject,MaiBody,MtyHtml,ProEmail,ProName1,ProName2
		into	vReceiver,vSender,vSubject,vBody,vHtml,vProEmail,vProName1,vProName2
		from	PurrProfiles
		join	PurrMailTypes			on (MtyKey = vMtyKey)
				join	PurrMails		on (MaiMtyId = MtyId and MaiLanId = ProLanId)
				join	PurrMailSenders	on (MseId = MtyMseId)
		where	ProId = vProId;

		set vErrorLevel := 100300;
		-- Was an action type passed by the json?
		if vPatSDesc is not null then
			-- Select Action Parameters!
			select	PfaId,PfaValueC,PfaValueN,PfaValueD
			into	vPfaId,vPfaValueC,vPfaValueN,vPfaValueD
			from	PurrProfileActions
			join	PurrProfileActionTypes	on (PatId = PfaPatId and PatSDesc = vPatSDesc)
			where	PfaProId = vProId
			and		PfaActionKey = vActionKey;
			-- If no action found throw excepton!
			if vPfaId is null then
				call ThrowError(concat('No ProfileAction found for ProId=',cast(vProId as char),';PatSDesc=',vMtyKey,';ActionKey=',vActionKey));
			end if;
		end if;

		set vErrorLevel := 100400;
		-- Build Xml
		set pOutput := concat
		(
			'<Data>'								,char(10),
			'	<Sender>',vSender,'</Sender>'		,char(10),
			'	<Receiver>',vReceiver,'</Receiver>'	,char(10),
			'	<Subject>',vSubject,'</Subject>'	,char(10),
			'	<Body>',vBody,'</Body>'				,char(10),
			'	<Html>',vHtml,'</Html>'				,char(10),
			'</Data>'								,char(10)
		);

		set vErrorLevel := 100500;
		-- Replace Parameters
		set pOutput := replace(pOutput, '{Item!ProEmail}', ifnull(vProEmail,''));
		set pOutput := replace(pOutput, '{Item!ProName1}', ifnull(vProName1,''));
		set pOutput := replace(pOutput, '{Item!ProName2}', ifnull(vProName2,''));
		set pOutput := replace(pOutput, '{Item!ActionKey}', ifnull(vActionKey,''));
		set pOutput := replace(pOutput, '{Item!PfaValueC}', ifnull(vPfaValueC,''));
		set pOutput := replace(pOutput, '{Item!PfaValueN}', ifnull(vPfaValueN,''));
		set pOutput := replace(pOutput, '{Item!PfaValueD}', ifnull(date_format(vPfaValueD, '%Y-%m-%dT%H:%i:%s'),''));
	end;
end;
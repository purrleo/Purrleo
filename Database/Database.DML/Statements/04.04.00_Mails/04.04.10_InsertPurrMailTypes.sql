use Purrleo;
-- -------------------------------------------------------------------
-- 04.04.10_InsertPurrMailTypes.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											22.07.2024	--
-- Description:														--
-- Insert Mail Types!												--
-- -------------------------------------------------------------------
insert into PurrMailTypes (MtyLmDate, MtyEDate, MtyKey, MtyMseId, MtyDesc, MtyReceiver, MtyHtml)
select current_timestamp(), MaxDate(), MtyKey, MtyMseId, MtyDesc, MtyReceiver, MtyHtml
from (
	select	'PRO_CREATED'													as MtyKey,
			(select MseId from PurrMailSenders where MseKey = 'contact')	as MtyMseId,
			'Profile Created Mail'											as MtyDesc,
			'{Item!ProEmail}'												as MtyReceiver,
			'Y'																as MtyHtml
	from	dual
	union
	select	'PRO_DELETED'													as MtyKey,
			(select MseId from PurrMailSenders where MseKey = 'contact')	as MtyMseId,
			'Profile Deleted Mail'											as MtyDesc,
			'{Item!ProEmail}'												as MtyReceiver,
			'Y'																as MtyHtml
	from	dual
	union
	select	'PASSWORD_RESET'												as MtyKey,
			(select MseId from PurrMailSenders where MseKey = 'contact')	as MtyMseId,
			'Profile Reset Mail'											as MtyDesc,
			'{Item!ProEmail}'												as MtyReceiver,
			'Y'																as MtyHtml
	from	dual
	union
	select	'EMAIL_CHANGED'													as MtyKey,
			(select MseId from PurrMailSenders where MseKey = 'contact')	as MtyMseId,
			'Profile Changed Mail'											as MtyDesc,
			'{Item!PfaValueC}'												as MtyReceiver,
			'Y'																as MtyHtml
	from	dual

) as MailTypes;
use Purrleo;
-- -------------------------------------------------------------------
-- 04.04.01_InsertPurrMailSenders.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											22.07.2024	--
-- Description:														--
-- Insert Mail Senders!												--
-- -------------------------------------------------------------------
insert into PurrMailSenders (MseLmDate, MseEDate, MseKey, MseDesc, MseSmtpAddress, MseSmtpPort, MseUsername, MsePassword)
select current_timestamp(), MaxDate(), MseKey, MseDesc, MseSmtpAddress, MseSmtpPort, MseUsername, MsePassword
from (
	select	'support'				as MseKey,
			'Purrleo Support'		as MseDesc,
			'smtp.gmail.com'		as MseSmtpAddress,
			587						as MseSmtpPort,
			'support@purrleo.com'	as MseUsername,
			'****'					as MsePassword
	from	dual
	union
	select	'contact'				as MseKey,
			'Purrleo Contact'		as MseDesc,
			'smtp.gmail.com'		as MseSmtpAddress,
			587						as MseSmtpPort,
			'contact@purrleo.com'	as MseUsername,
			'****'					as MsePassword
	from	dual
) as MailSenders;
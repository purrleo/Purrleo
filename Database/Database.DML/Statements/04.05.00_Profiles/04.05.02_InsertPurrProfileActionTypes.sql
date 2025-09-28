use Purrleo;
-- -------------------------------------------------------------------
-- 04.05.02_InsertPurrProfileActionTypes.sql						--
-- -------------------------------------------------------------------
-- © Purrleo											22.07.2024	--
-- Description:														--
-- Insert Profile Action Types!										--
-- -------------------------------------------------------------------
insert into PurrProfileActionTypes (PatLmDate, PatEDate, PatTime, PatSDesc, PatDesc, PatUnique, PatDataType, PatLovId)
select current_timestamp(), MaxDate(), PatTime, PatSDesc, PatDesc, PatUnique, PatDataType, PatLovId
from (
	select	sec_to_time(3600)							as PatTime,
			'EMAIL_ACTION'								as PatSDesc,
			'Action Type to verify an email address'	as PatDesc,
			'Y'											as PatUnique,
			'C'											as PatDataType,
			null										as PatLovId
	from dual
	union
	select	sec_to_time(600)							as PatTime,
			'RESET_ACTION'								as PatSDesc,
			'Action Type to reset a password'			as PatDesc,
			'Y'											as PatUnique,
			null										as PatDataType,
			null										as PatLovId
	from dual
	union
	select	sec_to_time(604800)							as PatTime,
			'RESTORE_ACTION'							as PatSDesc,
			'Action Type to restore a profile'			as PatDesc,
			'Y'											as PatUnique,
			null										as PatDataType,
			null										as PatLovId
	from dual
) as ProfileActionTypes;
use Purrleo;
-- -------------------------------------------------------------------
-- 04.03.01_InsertPurrEventScopes.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											21.07.2024	--
-- Description:														--
-- Insert Event Scopes!												--
-- -------------------------------------------------------------------
insert into PurrEventScopes (EscLmDate,EscEDate,EscItoId,EscDesc,EscTabName,EscPKColName)
select current_timestamp(),MaxDate(),EscItoId,EscDesc,EscTabName,EscPKColName
from (
	select	(select ItoId from PurrInternalObjects where ItoSDesc = 'PURR001601') as EscItoId,
			'Profiles' as EscDesc,
			'PURRPROFILES' as EscTabName,
			'PROID' as EscPKColName
	from dual
) as EventScopes;
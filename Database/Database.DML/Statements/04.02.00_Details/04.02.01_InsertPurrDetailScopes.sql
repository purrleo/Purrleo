use Purrleo;
-- -------------------------------------------------------------------
-- 04.02.01_InsertPurrDetailScopes.sql								--
-- -------------------------------------------------------------------
-- © Purrleo											21.07.2024	--
-- Description:														--
-- Insert Detail Scopes!											--
-- -------------------------------------------------------------------
insert into PurrDetailScopes (DscLmDate,DscEDate,DscItoId,DscDesc,DscTabName,DscPKColName)
select current_timestamp(),MaxDate(),DscItoId,DscDesc,DscTabName,DscPKColName
from (
	select	(select ItoId from PurrInternalObjects where ItoSDesc = 'PURR001601') as DscItoId,
			'Profiles' as DscDesc,
			'PURRPROFILES' as DscTabName,
			'PROID' as DscPKColName
	from dual
) as DetailScopes;
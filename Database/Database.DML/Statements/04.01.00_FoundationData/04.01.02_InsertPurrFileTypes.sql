use Purrleo;
-- -------------------------------------------------------------------
-- 04.01.02_InsertPurrFileTypes.sql									--
-- -------------------------------------------------------------------
-- © Purrleo											21.07.2024	--
-- Description:														--
-- Insert File Types!												--
-- -------------------------------------------------------------------
insert into PurrFileTypes (FtyLmDate, FtyKey, FtyExtension, FtyDesc)
select current_timestamp(), FtyKey, FtyExtension, FtyDesc
from (
	select 'PNG'	as FtyKey, '.png'	as FtyExtension, 'Portable Network Graphic'			as FtyDesc from dual union
	select 'JPEG'	as FtyKey, '.jpeg'	as FtyExtension, 'Joint Photographic Experts Group' as FtyDesc from dual union
	select 'JPG'	as FtyKey, '.jpg'	as FtyExtension, 'Joint Photographic Experts Group' as FtyDesc from dual union
	select 'PLM'	as FtyKey, '.plm'	as FtyExtension, '[P]urr[L]eo [M]essage'			as FtyDesc from dual union
	select 'PLC'	as FtyKey, '.plc'	as FtyExtension, '[P]urr[L]eo [C]ompressed'			as FtyDesc from dual
) as FileTypes;
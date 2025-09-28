use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.05_GenerateNewGUID.sql										--
-- -------------------------------------------------------------------
-- © Purrleo											17.03.2025	--
-- Description:														--
-- Get a new GUID in format.										--
-- -------------------------------------------------------------------
create function GenerateNewGUID() returns varchar(32)
begin
	return(upper(replace(UUID(), '-', '')));
end;
use Purrleo;
-- -------------------------------------------------------------------
-- 02.01.04_IsInList.sql											--
-- -------------------------------------------------------------------
-- © Purrleo											22.07.2024	--
-- Description:														--
-- Deterministic function to determine wether a value is in a list.	--
-- -------------------------------------------------------------------
create function IsInList(pInList varchar(1000), pValue varchar(100)) returns boolean deterministic
begin
	return (instr(concat(',',pInList,','), concat(',',pValue,',')) > 0);
end;
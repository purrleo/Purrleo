use Purrleo;
-- -------------------------------------------------------------------
-- ThrowError														--
-- -------------------------------------------------------------------
-- © Purrleo											30.06.2024	--
-- Description:														--
-- Throw a user defined exception. 									--
-- -------------------------------------------------------------------
create procedure ThrowError(pMessage varchar(1000))
begin
	signal sqlstate '45000' set message_text = pMessage;
end;
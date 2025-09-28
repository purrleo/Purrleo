update	PurrTexts
set		TexLmDate = $sysdate,
		TexDesc = $TexDesc,
		TexContent = $TexContent
where	TexId = $TexId;
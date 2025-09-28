insert into PurrImages
(
	ImgLmDate,
	ImgNo,
	ImgData,
	ImgImfId,
	ImgDyeId
)
values
(
	$sysdate,
	$ImgNo,
	zeroblob($ImgDataLength),
	(select ImfId from PurrImageFormats where ImfSDesc = $ImfSDesc),
	$ImgDyeId
);

select last_insert_rowid();
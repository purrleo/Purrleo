select		ImgId,
			ImgLmDate,
			ImgNo,
			ImgData,
			ImfSDesc
from		PurrImages
join		PurrImageFormats		on	ImfId = ImgImfId
where		ImgDyeId = $ImgDyeId
order by	ImgNo;
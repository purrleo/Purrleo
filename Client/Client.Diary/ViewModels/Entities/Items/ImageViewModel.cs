using Purrleo.Applications.Diary.Interfaces;
using Image = Purrleo.Applications.Diary.Models.Image;

namespace Purrleo.Applications.Diary.ViewModels.Entities.Items
{
	public class ImageViewModel : EntityViewModel
	{
		private Image _image;
		private MemoryStream _stream;
		public ImageViewModel(Image image, WriteMode writeMode = WriteMode.Update)
        {
			_image = image;
			_stream = new MemoryStream(Image.Data);
			WriteMode = writeMode;
			OnPropertyChangedForAll();
        }
		public override WriteMode WriteMode { get; set; }
		public override IEntityModel EntityModel => Image;
		public Image Image { get => _image; }
		public override DateTime LmDate => Image.LmDate;
		public int No => Image.No;
		public ImageSource Data => ImageSource.FromStream(() => new MemoryStream(Image.Data));
		public void Save(int dyeId)
		{
			try
			{
				switch (WriteMode)
				{
					case WriteMode.Insert:
						Image.Insert(Image, dyeId);
						break;
					case WriteMode.Delete:
						Image.Delete(Image, dyeId);
						break;
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine(ex.Message);
			}
		}
	}
}
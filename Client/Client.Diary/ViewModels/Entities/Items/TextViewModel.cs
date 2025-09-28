using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Models;

namespace Purrleo.Applications.Diary.ViewModels.Entities.Items
{
    public class TextViewModel : EntityViewModel
	{
        private Text _text;
		public TextViewModel(Text text, WriteMode writeMode = WriteMode.Update)
		{
			_text = text;
			WriteMode = writeMode;
			OnPropertyChangedForAll();
		}
		public override WriteMode WriteMode { get; set; }
		public override IEntityModel EntityModel => Text;
		public Text Text { get => _text; }
		public override DateTime LmDate => Text.LmDate;
		public string? Title
		{
			get => Text.Desc;
			set
			{
				Text.Desc = value;
				OnPropertyChanged(nameof(Title));
			}
		}
		public string? Content
		{
			get => Text.Content;
			set
			{
				Text.Content = value;
				OnPropertyChanged(nameof(Content));
			}
		}
		public void Save(int dyeId)
		{
			switch (WriteMode)
			{
				case WriteMode.Insert:
					Text.Insert(Text, dyeId);
					break;
				case WriteMode.Update:
					Text.Update(Text, dyeId);
					break;
				case WriteMode.Delete:
					Text.Delete(Text, dyeId);
					break;
			}
		}
	}
}
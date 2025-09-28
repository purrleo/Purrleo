using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Models;

namespace Purrleo.Applications.Diary.ViewModels.Entities.Items
{
	public class ActivityViewModel : EntityViewModel
	{
		private Activity _activity;
		public ActivityViewModel(Activity activity, DayViewModel? dayViewModel, WriteMode writeMode = WriteMode.Update)
		{
			_activity = activity;
			DayViewModel = dayViewModel;
			WriteMode = writeMode;
			OnPropertyChangedForAll();
		}
		public DayViewModel? DayViewModel { get; set; }
		public override WriteMode WriteMode { get; set; }
		public override IEntityModel EntityModel => Activity;
		public Activity Activity { get => _activity; }
		public override DateTime LmDate => Activity.LmDate;
		public string? Name
		{
			get => Activity.SDesc;
			set
			{
				Activity.SDesc = value;
				Changed = true;
				OnPropertyChanged(nameof(Name));
			}
		}
		public string? Description
		{
			get => Activity.Desc;
			set
			{
				Activity.Desc = value;
				Changed = true;
				OnPropertyChanged(nameof(Description));
			}
		}
		public TimeSpan Begin
		{
			get => Activity.Begin;
			set
			{
				if (Activity.Begin != value)
				{
					Activity.Begin = value;
					if (Activity.End < Activity.Begin)
					{
						Activity.End = Activity.Begin;
					}
					Changed = true;
					OnPropertyChangedForAll();
					DayViewModel?.UpdateActivities(this);
				}
			}
		}
		public TimeSpan End
		{
			get => Activity.End;
			set
			{
				if (Activity.End != value)
				{
					Activity.End = value;
					if (Activity.Begin > Activity.End)
					{
						Activity.Begin = Activity.End;
					}
					Changed = true;
					OnPropertyChangedForAll();
					DayViewModel?.UpdateActivities(this);
				}
			}
		}
		public int Type
		{
			get => (int)Activity.Type;
			set
			{
				Activity.Type = value;
				Changed = true;
				OnPropertyChanged(nameof(Type));
			}
		}
		public void Save(int? dyeId, int? dtpId)
		{
			switch (WriteMode)
			{
				case WriteMode.Insert:
					Activity.Insert(Activity, dyeId, dtpId);
					break;
				case WriteMode.Update:
					Activity.Update(Activity, dyeId, dtpId);
					break;
				case WriteMode.Delete:
					Activity.Delete(Activity, dyeId, dtpId);
					break;
			}
		}
	}
}
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Models;

namespace Purrleo.Applications.Diary.ViewModels.Entities.Items
{
    public class TaskViewModel : EntityViewModel
	{
		private Models.Task _task;
		public TaskViewModel(Models.Task task, WriteMode writeMode = WriteMode.Update)
		{
			_task = task;
			WriteMode = writeMode;
			OnPropertyChangedForAll();
		}
		public override WriteMode WriteMode { get;  set; }
		public override IEntityModel EntityModel => Task;
		public Models.Task Task { get => _task; }
		public override DateTime LmDate => Task.LmDate;
		public string? Description
		{
			get => Task.Desc;
			set
			{
				Task.Desc = value;
				Changed = true;
				OnPropertyChanged(nameof(Description));
			}
		}
		public bool Done
		{
			get => Task.Done;
			set
			{
				Task.Done = value;
				Changed = true;
				OnPropertyChanged(nameof(Done));
			}
		}
		public int Type
		{
			get => Task.Type;
			set
			{
				Task.Type = value;
				Changed = true;
				OnPropertyChanged(nameof(Type));
			}
		}
		public int Priority
		{
			get => Task.Priority;
			set
			{
				Task.Priority = value;
				Changed = true;
				OnPropertyChanged(nameof(Priority));
			}
		}
		public void Save(int? dyeId, int? dtpId)
		{
			switch (WriteMode)
			{
				case WriteMode.Insert:
					Models.Task.Insert(Task, dyeId, dtpId);
					break;
				case WriteMode.Update:
					Models.Task.Update(Task, dyeId, dtpId);
					break;
				case WriteMode.Delete:
					Models.Task.Delete(Task, dyeId, dtpId);
					break;
			}
		}
	}
}
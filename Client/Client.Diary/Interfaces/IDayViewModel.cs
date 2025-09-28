using Purrleo.Applications.Diary.ViewModels.Items;

namespace Purrleo.Applications.Diary.Interfaces
{
	public interface IDayViewModel
	{
		public List<ActivityViewModel> Activities { get; }
		public List<TaskViewModel> Tasks { get; }
		public void InsertActivity();
		public void InsertTask();
	}
}
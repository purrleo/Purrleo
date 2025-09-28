using Purrleo.Applications.Diary.Models;

namespace Purrleo.Applications.Diary.Interfaces
{
	public interface IDayModel
	{
		public List<Activity> Activities { get; set; }
		public List<Models.Task> Tasks { get; set; }
	}
}

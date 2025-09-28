using Purrleo.Applications.Diary.ViewModels;

namespace Purrleo.Applications.Diary.Interfaces
{
	public interface IDayView
	{
		public DayViewModel DayViewModel { get; }
		public void Rebuild();
		public void ItemsChanged(object? sender, EventArgs e);
	}
}
//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels.Entities.Items;
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Models;

namespace Purrleo.Applications.Diary.ViewModels.Entities
{
	/// <summary>
	/// Base class for DayType ViewModels.
	/// </summary>
	public abstract class DayViewModel : EntityViewModel
	{

		#region members

		/// <summary>
		/// Expose the DayType Model as IDayModel
		/// </summary>
		public abstract IDayModel DayModel { get; }
		/// <summary>
		/// All ActivityViewModels with the pending changes applied.
		/// </summary>
		public abstract List<ActivityViewModel> Activities { get; }
		/// <summary>
		/// All TaskViewModels with the pending changes applied.
		/// </summary>
		public abstract List<TaskViewModel> Tasks { get; }
		/// <summary>
		/// EventHandler for signaling a change in the contained Items.
		/// </summary>
		public EventHandler? ItemsChanged { get; set; }

		#endregion

		#region methodes

		/// <summary>
		/// Insert a new activity.
		/// </summary>
		public abstract void InsertActivity();
		/// <summary>
		/// Insert a new task.
		/// </summary>
		public abstract void InsertTask();
		/// <summary>
		/// Save all pending changes to the DayType and contained items.
		/// </summary>
		public abstract void Save();
		/// <summary>
		/// Update all Activities after an Activity is changed to ensurenot overlap in times.
		/// </summary>
		/// <param name="changedViewModel">The changed Activities ViewModel</param>
		public void UpdateActivities(ActivityViewModel changedViewModel)
		{
			foreach (var activityViewModel in Activities.Where(vm => vm != changedViewModel))
			{
				if (activityViewModel.Begin >= changedViewModel.Begin && activityViewModel.End <= changedViewModel.End)
				{
					activityViewModel.WriteMode = WriteMode.Delete;
				}
				else if (activityViewModel.Begin < changedViewModel.Begin && activityViewModel.End > changedViewModel.End)
				{
					activityViewModel.Activity.End = changedViewModel.Begin;
				}
				else if (changedViewModel.Begin <= activityViewModel.Begin && changedViewModel.End > activityViewModel.Begin)
				{
					activityViewModel.Activity.Begin = changedViewModel.End;
				}
				else if (changedViewModel.Begin < activityViewModel.End && changedViewModel.End >= activityViewModel.End)
				{
					activityViewModel.Activity.End = changedViewModel.Begin;
				}
			}
			ItemsChanged?.Invoke(this, EventArgs.Empty);
		}

		#endregion

	}
}
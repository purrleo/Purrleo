//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Models;
using Purrleo.Applications.Diary.ViewModels.Entities.Goals;

namespace Purrleo.Applications.Diary.ViewModels.Layout
{
	/// <summary>
	/// Implements the goals display collection functionality.
	/// </summary>
	public class GoalsViewModel
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the GoalsViewModel class.
		/// </summary>
		public GoalsViewModel()
		{
			_goalViewModels = Goal.All().Select(goal => new GoalViewModel(goal, DateTime.Today)).ToList();
			Date = DateTime.Today;
		}

		#endregion

		#region members

		/// <summary>
		/// All goals loaded in to their respective templates.
		/// </summary>
		private List<GoalViewModel> _goalViewModels;
		/// <summary>
		/// Expose all goals with pending changes applied.
		/// </summary>
		public List<GoalViewModel> GoalViewModels => _goalViewModels.Where(vm => vm.WriteMode == WriteMode.Insert || vm.WriteMode == WriteMode.Update).ToList();
		/// <summary>
		/// Are there any current goals.
		/// </summary>
		public bool HasCurrentGoals => CurrentGoals.Count > 0;
		/// <summary>
		/// Are there any future goals.
		/// </summary>
		public bool HasFutureGoals => FutureGoals.Count > 0;
		/// <summary>
		/// Are there any past goals. 
		/// </summary>
		public bool HasPastGoals => PastGoals.Count > 0;
		/// <summary>
		/// Expose all current goals with pending changes applied.
		/// </summary>
		public List<GoalViewModel> CurrentGoals => GoalViewModels.Where(vm => vm.Running).ToList();
		/// <summary>
		/// Expose all future goals with pending changes applied.
		/// </summary>
		public List<GoalViewModel> FutureGoals => GoalViewModels.Where(vm => vm.Coming).ToList();
		/// <summary>
		/// Expose all past goals with pending changes applied.
		/// </summary>
		public List<GoalViewModel> PastGoals => GoalViewModels.Where(vm => vm.Over || vm.Completed).ToList();
		/// <summary>
		/// The Date to display.
		/// </summary>
		public DateTime Date { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Create a new Goal from existing goals as context.
		/// </summary>
		/// <returns>The new goals data model.</returns>
		public Goal NewGoal()
		{
			return Goal.FromContext(GoalViewModels.Select(vm => vm.Goal).ToList());
		}
		/// <summary>
		/// Load all goals.
		/// </summary>
		public void Load()
		{
			_goalViewModels = Goal.All().Select(goal => new GoalViewModel(goal, Date)).ToList();
		}
		/// <summary>
		/// Save all pending changes.
		/// </summary>
		public void Save()
		{
			foreach (var goalViewModel in _goalViewModels)
			{
				goalViewModel.Save();
			}
		}
		/// <summary>
		/// Filter a List of GoalViewModels by a search string.
		/// </summary>
		/// <param name="searchString">The search string</param>
		/// <param name="goalViewModels">The Goal viewmodels</param>
		/// <returns>Filtered list of goals</returns>
		public List<GoalViewModel> Search(string? searchString, List<GoalViewModel> goalViewModels)
		{
			if (searchString == null)
			{
				return goalViewModels;
			}
			var matchRates = new List<(GoalViewModel viewModel, int matchRate)>();
			foreach (var goalViewModel in goalViewModels)
			{
				int matchRate = -1;
				if (goalViewModel.Name != null)
				{
					matchRate = goalViewModel.Name.IndexOf(searchString);
				}
				matchRates.Add((goalViewModel, matchRate));
			}
			return matchRates.Where(mr => mr.matchRate != -1).OrderBy(mr => mr.matchRate).Select(mr => mr.viewModel).ToList();
		}

		#endregion
	}
}

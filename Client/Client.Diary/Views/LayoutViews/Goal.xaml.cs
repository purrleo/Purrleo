//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels.Goals;
using Purrleo.Applications.Diary.ViewModels;

namespace Purrleo.Applications.Diary.Views.Layout
{
	/// <summary>
	/// Implements the Goal editor specific functionality.
	/// </summary>
	public partial class Goal : LayoutView
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Goal class.
		/// </summary>
		/// <param name="layout">The this view containing Layout</param>
		/// <param name="goal">The data model</param>
		public Goal(Pages.Layout layout, Models.Goal goal) : base(layout)
		{
			InitializeComponent();
			_viewModel = new GoalViewModel(goal, DateTime.Today, WriteMode.Insert);
			BindingContext = _viewModel;
		}

		#endregion

		#region members

		/// <summary>ViewModel</summary>
		private GoalViewModel _viewModel;
		/// <summary>ViewTitle</summary>
		public override string Title => "Goal";

		#endregion

		#region methods

		/// <summary>
		/// Save all pending changes.
		/// </summary>
		public override void OnPopFrom()
		{
			_viewModel.Save();
		}

		#endregion

	}
}
//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels;

namespace Purrleo.Applications.Diary.Views.Layout
{
	/// <summary>
	/// Implements a Goals specific functionality.
	/// </summary>
	public partial class Goals : LayoutView
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Goals class.
		/// </summary>
		/// <param name="layout">The this view containing Layout</param>
		public Goals(Pages.Layout layout) : base(layout)
		{
			InitializeComponent();
			_viewModel = new GoalsViewModel();
			BindingContext = _viewModel;
			Build();
		}

		#endregion

		#region members

		/// <summary>ViewModel</summary>
		private GoalsViewModel _viewModel;
		/// <summary>ViewTitle</summary>
		public override string Title => "Goals";

		#endregion

		#region methods

		/// <summary>
		/// Save all pending changes and reload the content.
		/// </summary>
		public void Rebuild()
		{
			_viewModel.Save();
			_viewModel.Load();
			Build();
		}
		/// <summary>
		/// Build the collection.
		/// </summary>
		private void Build()
		{
			CurrentGoalCollection.Clear();
			FutureGoalCollection.Clear();
			PastGoalCollection.Clear();
			foreach (var goalViewModel in _viewModel.CurrentGoals)
			{
				CurrentGoalCollection.Add(new Controls.Goal(this, goalViewModel));
			}
			foreach (var goalViewModel in _viewModel.FutureGoals)
			{
				FutureGoalCollection.Add(new Controls.Goal(this, goalViewModel));
			}
			foreach (var goalViewModel in _viewModel.PastGoals)
			{
				PastGoalCollection.Add(new Controls.Goal(this, goalViewModel));
			}
		}
		/// <summary>
		/// Insert a new goal and push to the editor.
		/// </summary>
		private void Insert(object? sender, EventArgs e)
		{
			_viewModel.Save();
			_layout.PushView(new Goal(_layout, _viewModel.NewGoal()));
		}
		/// <summary>
		/// Save all pending changes.
		/// </summary>
		public override void OnPopFrom()
		{
			_viewModel.Save();
		}
		/// <summary>
		/// Load the content.
		/// </summary>
		public override void OnPopTo()
		{
			_viewModel.Load();
			Build();
		}

		#endregion

	}
}
//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Controls.Day.Collections;
using Purrleo.Applications.Diary.Controls.Day;
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.ViewModels.Day;
using Purrleo.Applications.Diary.ViewModels;

namespace Purrleo.Applications.Diary.Views.Layout
{
	/// <summary>
	/// Implements DayTemplate specific functionality.
	/// </summary>
	public partial class DayTemplate : LayoutView, IDayView
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the DayEntry class.
		/// </summary>
		/// <param name="layout">The this view containing Layout</param>
		/// <param name="viewModel">The managing ViewModel</param>
		public DayTemplate(Pages.Layout layout, DayTemplateViewModel viewModel) : base(layout)
		{
			InitializeComponent();
			_viewModel = viewModel;
			DayViewModel.ItemsChanged += ItemsChanged;
			BindingContext = _viewModel;
			Activities = new Activities(this);
			Tasks = new Tasks(this);
			DisplayCollection = Activities;
		}

		#endregion

		#region members

		/// <summary>ViewModel</summary>
		private DayTemplateViewModel _viewModel;
		/// <summary>ViewTitle</summary>
		public override string Title => "DayTemplate";
		/// <summary>
		/// The displayed collection.
		/// </summary>
		public Collection DisplayCollection
		{
			get => (Collection)DayContent.Content;
			set => DayContent.Content = value;
		}
		/// <summary>
		/// Expose the ViewModel.
		/// </summary>
		public DayViewModel DayViewModel => _viewModel;
		/// <summary>
		/// The Activity collection.
		/// </summary>
		public Activities Activities { get; set; }
		/// <summary>
		/// The Task collection.
		/// </summary>
		public Tasks Tasks { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Insert a new item on the displayed collection.
		/// </summary>
		private void Insert(object? sender, EventArgs e) => DisplayCollection.Insert();
		/// <summary>
		/// Rebuild the DayEntry and contained collections.
		/// </summary>
		public void Rebuild()
		{
			_viewModel.Save();
			_viewModel = new DayTemplateViewModel(Models.DayTemplate.FromId(_viewModel.DayTemplate.Id), WriteMode.Update);
			DayViewModel.ItemsChanged += ItemsChanged;
			Activities.Build();
			Tasks.Build();
		}
		/// <summary>
		/// Call Rebuild.
		/// </summary>
		public void ItemsChanged(object? sender, EventArgs e)
		{
			Rebuild();
		}
		/// <summary>
		/// Display the Activity collection.
		/// </summary>
		private void DisplayActivities(object? sender, EventArgs e) => DisplayCollection = Activities;
		/// <summary>
		/// Display the Task collection.
		/// </summary>
		private void DisplayTasks(object? sender, EventArgs e) => DisplayCollection = Tasks;
		/// <summary>
		/// Save all pending changes.
		/// </summary>
		public override void OnPopFrom() => _viewModel.Save();

		#endregion

	}
}
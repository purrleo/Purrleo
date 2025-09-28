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
	/// Implements DayEntry specific functionality.
	/// </summary>
	public partial class DayEntry : LayoutView, IDayView
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the DayEntry class.
		/// </summary>
		/// <param name="layout">The this view containing Layout</param>
		/// <param name="date">The DayEntry date</param>
		public DayEntry(Pages.Layout layout, DateTime date) : base(layout)
		{
			InitializeComponent();
			_viewModel = new DayEntryViewModel(date);
			DayViewModel.ItemsChanged += ItemsChanged;
			BindingContext = _viewModel;
			Activities = new Activities(this);
			Tasks = new Tasks(this);
			Texts = new Texts(this);
			Images = new Images(this);
			DisplayActivities(this, EventArgs.Empty);
		}

		#endregion

		#region members

		/// <summary>ViewModel</summary>
		private DayEntryViewModel _viewModel;
		/// <summary>ViewTitle</summary>
		public override string Title => "DayEntry";
		/// <summary>
		/// The displayed collection.
		/// </summary>
		public Collection DisplayCollection
		{
			get => (Collection)DayContent.Content;
			set => DayContent.Content = value;
		}
		/// <summary>
		/// Expose the ViewModel as DayViewModel.
		/// </summary>
		public DayViewModel DayViewModel => DayEntryViewModel;
		/// <summary>
		/// Expose the ViewModel.
		/// </summary>
		public DayEntryViewModel DayEntryViewModel => _viewModel;
		/// <summary>
		/// The Activity collection.
		/// </summary>
		public Activities Activities { get; set; }
		/// <summary>
		/// The Task collection.
		/// </summary>
		public Tasks Tasks { get; set; }
		/// <summary>
		/// The Text collection.
		/// </summary>
		public Texts Texts { get; set; }
		/// <summary>
		/// The Image collection.
		/// </summary>
		public Images Images { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Insert a new item on the displayed collection.
		/// </summary>
		private void Insert(object? sender, EventArgs e)
		{
			DisplayCollection.Insert();
		}
		/// <summary>
		/// Rebuild the DayEntry and contained collections.
		/// </summary>
		public void Rebuild()
		{
			_viewModel.Save();
			_viewModel = new DayEntryViewModel(_viewModel.Date);
			DayViewModel.ItemsChanged += ItemsChanged;
			Activities.Build();
			Tasks.Build();
			Texts.Build();
			Images.Build();
		}
		/// <summary>
		/// Call Rebuild.
		/// </summary>
		public void ItemsChanged(object? sender, EventArgs e)
		{
			System.Diagnostics.Debug.WriteLine("ITEMS CHANGED");
			Rebuild();
		}
		/// <summary>
		/// Display the Activity collection.
		/// </summary>
		private void DisplayActivities(object? sender, EventArgs e)
		{
			DisplayCollection = Activities;
		}
		/// <summary>
		/// Display the Task collection.
		/// </summary>
		private void DisplayTasks(object? sender, EventArgs e)
		{
			DisplayCollection = Tasks;
		}
		/// <summary>
		/// Display the Text collection.
		/// </summary>
		private void DisplayTexts(object? sender, EventArgs e)
		{
			DisplayCollection = Texts;
		}
		/// <summary>
		/// Display the Image collection.
		/// </summary>
		private void DisplayImages(object? sender, EventArgs e)
		{
			DisplayCollection = Images;
		}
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
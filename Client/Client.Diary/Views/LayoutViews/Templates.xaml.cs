//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Controls;
using Purrleo.Applications.Diary.ViewModels;
using Purrleo.Applications.Diary.ViewModels.Day;

namespace Purrleo.Applications.Diary.Views.Layout
{
	/// <summary>
	/// Implements templates display collection functionality.
	/// </summary>
	public partial class Templates : LayoutView
	{
		
		#region constructors

		/// <summary>
		/// Initializes a new instance of the Templates class.
		/// </summary>
		/// <param name="layout">The this view containing Layout</param>
		public Templates(Pages.Layout layout) : base(layout)
		{
			InitializeComponent();
			_viewModel = new TemplatesViewModel();
			BindingContext = _viewModel;
			Build();
		}

		#endregion

		#region members

		/// <summary>ViewModel</summary>
		private TemplatesViewModel _viewModel;
		/// <summary>ViewTitle</summary>
		public override string Title => "Templates";

		#endregion

		#region methods

		/// <summary>
		/// Push to the template editor using a loaded template.
		/// </summary>
		public void Push(DayTemplateViewModel dayTemplateViewModel)
		{
			_viewModel.Save();
			_layout.PushView(new DayTemplate(_layout, dayTemplateViewModel));
		}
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
		/// Build the display using all loaded templates from the viewmodel.
		/// </summary>
		private void Build()
		{
			TemplatesCollection.Clear();
			foreach (var dayTemplateViewModel in _viewModel.DayTemplateViewModels)
			{
				TemplatesCollection.Add(new Template(this, dayTemplateViewModel));
			}
		}
		/// <summary>
		/// Eventhandler to insert a new template.
		/// </summary>
		private void Insert(object? sender, EventArgs e)
		{
			_viewModel.InsertTemplate();
			Build();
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
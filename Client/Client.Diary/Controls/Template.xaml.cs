//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels.Day;
using Purrleo.Applications.Diary.Views.Layout;

namespace Purrleo.Applications.Diary.Controls
{
	/// <summary>
	/// Implements the template display functionality.
	/// </summary>
	public partial class Template : ContentView
	{
		#region constructor

		/// <summary>
		/// Initializes a new instance of the Template class.
		/// </summary>
		/// <param name="templates"></param>
		/// <param name="viewModel"></param>
		public Template(Templates templates, DayTemplateViewModel viewModel)
		{
			InitializeComponent();
			_templates = templates;
			_viewModel = viewModel;
			BindingContext = _viewModel;
		}

		#endregion

		#region members

		/// <summary>ViewModel</summary>
		private DayTemplateViewModel _viewModel;
		/// <summary>Containing Collection</summary>
		private Templates _templates;

		#endregion

		#region methods

		/// <summary>
		/// Open the displayed Template.
		/// </summary>
		private void OpenDayTemplate(object? sender, EventArgs e)
		{
			_templates.Push(_viewModel);
		}
		/// <summary>
		/// Query the deletion of the displayed Template.
		/// </summary>
		private async void QueryDelete(object? sender, EventArgs e)
		{
			bool delete = await Application.Current!.MainPage!.DisplayAlert("Delete", "Do you want to delete this item permanently?", "Yes", "No");
			if (delete)
			{
				_viewModel.Delete();
				_templates.Rebuild();
			}
		}

		#endregion

	}
}
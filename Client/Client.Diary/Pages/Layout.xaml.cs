using Purrleo.Applications.Diary.Views;
using Purrleo.Applications.Diary.Tools;

namespace Purrleo.Applications.Diary.Pages
{
	public partial class Layout : ContentPage
	{
		private List<LayoutView> _viewStack = new List<LayoutView>();
		public Layout()
		{
			InitializeComponent();
			PushView(new Views.Layout.Home(this));
		}
		public void PushView(LayoutView contentView)
		{
			try
			{
				_viewStack.Add(contentView);
				LayoutContent.Content = (ContentView)contentView;
				ViewTitle.Text = contentView.Title;
				if (_viewStack.Count > 1)
				{
					LayoutBackButton.InputTransparent = false;
					LayoutBackButton.IsVisible = true;
				}
			}
			catch (Exception ex)
			{
				Error.Log($"Purrleo.Application.Diary.Pages.Layout.PushView() threw '{ex.Message}'");
				Error.Handle(null);
			}
		}
		public void PopView(object? sender, EventArgs e)
		{
			try
			{
				_viewStack.Last().OnPopFrom();
				_viewStack.Remove(_viewStack.Last());
				_viewStack.Last().OnPopTo();
				LayoutContent.Content = (ContentView)_viewStack.Last();
				ViewTitle.Text = _viewStack.Last().Title;
				if (_viewStack.Count == 1)
				{
					LayoutBackButton.InputTransparent = true;
					LayoutBackButton.IsVisible = false;
				}
			}
			catch (Exception ex)
			{
				Error.Log($"Purrleo.Application.Diary.Pages.Layout.PopView() threw '{ex.Message}'");
				Error.Handle(null);
			}
		}
		private void PushSettings(object? sender, EventArgs e)
		{

		}
		private void PushProfile(object? sender, EventArgs e)
		{

		}
	}
}
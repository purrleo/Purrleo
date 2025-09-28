using Purrleo.Applications.Diary.Tools;
using System.Diagnostics;

namespace Purrleo.Applications.Diary
{
    public partial class App : Application
    {
		public App()
		{
			InitializeComponent();
			_ = Initialize();
		}
		public async Task Initialize()
		{
			try
			{
				MainPage = new Pages.Start();
				await Task.Delay(2);
				await Error.Initialize();
				Storage.Initialize();
				await Tools.Resources.Initialize();
				await Settings.Initialize();
				MainPage = new Pages.Layout();
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex);
			}
		}
	}
}
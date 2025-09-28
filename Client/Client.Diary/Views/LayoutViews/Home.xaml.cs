namespace Purrleo.Applications.Diary.Views.Layout
{
	public partial class Home : LayoutView
	{
		public Home(Pages.Layout layout) : base(layout)
		{
			InitializeComponent();
		}
		public override string Title => "Home";
		private void PushCalendar(object? sender, EventArgs e)
		{
			_layout.PushView(new Calendar(_layout));
		}
		private void PushGoals(object? sender, EventArgs e)
		{
			_layout.PushView(new Goals(_layout));
		}
		private void PushTemplates(object? sender, EventArgs e)
		{
			_layout.PushView(new Templates(_layout));
		}
	}
}
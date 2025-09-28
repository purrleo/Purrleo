namespace Purrleo.Applications.Diary.Controls.Layout
{
	public partial class SectionSeperator : ContentView
	{
		public SectionSeperator()
		{
			InitializeComponent();
		}
		public string Text
		{
			get => Label.Text;
			set => Label.Text = value;
		}
	}
}
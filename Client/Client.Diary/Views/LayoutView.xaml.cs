namespace Purrleo.Applications.Diary.Views
{
	public abstract class LayoutView : ContentView
	{
		protected Pages.Layout _layout;
		public LayoutView(Pages.Layout layout) => _layout = layout;
		public abstract string Title { get; }
		public virtual void OnPopFrom() { }
		public virtual void OnPopTo() { }
		public virtual void OnPush() { }
	}
}
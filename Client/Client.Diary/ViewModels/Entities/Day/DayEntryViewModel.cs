//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Models.Entities;
using Purrleo.Applications.Diary.ViewModels.Entities.Items;

namespace Purrleo.Applications.Diary.ViewModels.Entities.Day
{
	/// <summary>
	/// Implements DayEntry specific functionality.
	/// </summary>
    public class DayEntryViewModel : DayViewModel
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the DayEntryViewModel class.
		/// </summary>
		/// <param name="date">The date of the DayEntry.</param>
		public DayEntryViewModel(DateTime date)
		{
			_dayEntry = DayEntry.FromDate(date);
			_activityViewModels = _dayEntry.Activities.Select(activity => new ActivityViewModel(activity, this, WriteMode.Update)).ToList();
			_taskViewModels = _dayEntry.Tasks.Select(task => new TaskViewModel(task, WriteMode.Update)).ToList();
			_imageViewModels = _dayEntry.Images.Select(image => new ImageViewModel(image, WriteMode.Update)).ToList();
			_textViewModels = _dayEntry.Texts.Select(text => new TextViewModel(text, WriteMode.Update)).ToList();
			OnPropertyChangedForAll();
		}

		#endregion

		#region members

		/// <summary>
		/// The managed data model.
		/// </summary>
		private DayEntry _dayEntry;
		/// <summary>
		/// The contained activities loaded into their respective viewmodels.
		/// </summary>
		private List<ActivityViewModel> _activityViewModels;
		/// <summary>
		/// The contained tasks loaded into their respective viewmodels.
		/// </summary>
		private List<TaskViewModel> _taskViewModels;
		/// <summary>
		/// The contained images loaded into their respective viewmodels.
		/// </summary>
		private List<ImageViewModel> _imageViewModels;
		/// <summary>
		/// The contained texts loaded into their respective viewmodels.
		/// </summary>
		private List<TextViewModel> _textViewModels;
		/// <summary>
		/// The write action to execute on save.
		/// </summary>
		public override WriteMode WriteMode { get; set; } = WriteMode.None;
		/// <summary>
		/// Expose the managed data model as EntityModel.
		/// </summary>
		public override IEntityModel EntityModel => DayEntry;
		/// <summary>
		/// Expose the managed data model as IDayModel.
		/// </summary>
		public override IDayModel DayModel => DayEntry;
		/// <summary>
		/// Expose the managed data model.
		/// </summary>
		public DayEntry DayEntry => _dayEntry;
		/// <summary>
		/// The date of last modification.
		/// </summary>
		public override DateTime LmDate => DayEntry.LmDate;
		/// <summary>
		/// The date of the DayEntry.
		/// </summary>
		public DateTime Date => DayEntry.Date;
		/// <summary>
		/// The EntryDay as string.
		/// </summary>
		public string Day => Date.ToString("dd.MM.yyyy");
		/// <summary>
		/// All ActivityViewModels to be displayed with the pending changes applied.
		/// </summary>
		public override List<ActivityViewModel> Activities => _activityViewModels.Where(vm => vm.WriteMode == WriteMode.Insert || vm.WriteMode == WriteMode.Update).ToList();
		/// <summary>
		/// All TaskViewModels to be displayed with the pending changes applied.
		/// </summary>
		public override List<TaskViewModel> Tasks => _taskViewModels.Where(vm => vm.WriteMode == WriteMode.Insert || vm.WriteMode == WriteMode.Update).ToList();
		/// <summary>
		/// All ImageViewModels to be displayed with the pending changes applied.
		/// </summary>
		public List<ImageViewModel> Images => _imageViewModels.Where(vm => vm.WriteMode == WriteMode.Insert || vm.WriteMode == WriteMode.Update).ToList();
		/// <summary>
		/// All TextViewModels to be displayed with the pending changes applied.
		/// </summary>
		public List<TextViewModel> Texts => _textViewModels.Where(vm => vm.WriteMode == WriteMode.Insert || vm.WriteMode == WriteMode.Update).ToList();

		#endregion

		#region methods

		/// <summary>
		/// Insert a new activity.
		/// </summary>
		public override void InsertActivity()
		{
			_activityViewModels.Add(new ActivityViewModel(Activity.FromContext(_activityViewModels.Select(vm => vm.Activity).ToList()), this, WriteMode.Insert));
		}
		/// <summary>
		/// Insert a new task.
		/// </summary>
		public override void InsertTask()
		{
			_taskViewModels.Add(new TaskViewModel(Models.Task.FromContext(_taskViewModels.Select(vm => vm.Task).ToList()), WriteMode.Insert));
		}
		/// <summary>
		/// Insert a new text.
		/// </summary>
		public void InsertText()
		{
			_textViewModels.Add(new TextViewModel(Text.FromContext(_textViewModels.Select(vm => vm.Text).ToList()), WriteMode.Insert));
		}
		/// <summary>
		/// Insert a new image.
		/// </summary>
		public void InsertImage(string path)
		{
			_imageViewModels.Add(new ImageViewModel(Models.Image.FromContext(_imageViewModels.Select(vm => vm.Image).ToList(), path), WriteMode.Insert));
		}
		/// <summary>
		/// Save all pending changes to the contained items.
		/// </summary>
		public override void Save()
		{
			foreach (var activityViewModel in _activityViewModels) { activityViewModel.Save(DayEntry.Id, null); }
			foreach (var imageViewModel in _imageViewModels) { imageViewModel.Save(DayEntry.Id); }
			foreach (var taskViewModel in _taskViewModels) { taskViewModel.Save(DayEntry.Id, null); }
			foreach (var textViewModel in _textViewModels) { textViewModel.Save(DayEntry.Id); }
		}

		#endregion

	}
}
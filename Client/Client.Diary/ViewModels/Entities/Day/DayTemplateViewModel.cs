//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Models;
using Purrleo.Applications.Diary.ViewModels.Items;

namespace Purrleo.Applications.Diary.ViewModels.Entities.Day
{
	/// <summary>
	/// Implements DayTemplate specific functionality.
	/// </summary>
	public class DayTemplateViewModel : DayViewModel
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the DayTemplateViewModel class.
		/// </summary>
		/// <param name="dayTemplate">The managed data model</param>
		/// <param name="writeMode">The WriteMode to apply to the Model</param>
		public DayTemplateViewModel(DayTemplate dayTemplate, WriteMode writeMode)
		{
			_dayTemplate = dayTemplate;
			WriteMode = writeMode;
			_activityViewModels = dayTemplate.Activities.Select(activity => new ActivityViewModel(activity, this, WriteMode.Update)).ToList();
			_taskViewModels = dayTemplate.Tasks.Select(task => new TaskViewModel(task, WriteMode.Update)).ToList();
			OnPropertyChangedForAll();
		}

		#endregion

		#region members

		/// <summary>
		/// The managed data model.
		/// </summary>
		private DayTemplate _dayTemplate;
		/// <summary>
		/// The contained activities loaded into their respective viewmodels.
		/// </summary>
		private List<ActivityViewModel> _activityViewModels;
		/// <summary>
		/// The contained tasks loaded into their respective viewmodels.
		/// </summary>
		private List<TaskViewModel> _taskViewModels;
		/// <summary>
		/// The write action to execute on save.
		/// </summary>
		public override WriteMode WriteMode { get; set; }
		/// <summary>
		/// Expose the managed data model as EntityModel.
		/// </summary>
		public override IEntityModel EntityModel => DayTemplate;
		/// <summary>
		/// Expose the managed data model as IDayModel.
		/// </summary>
		public override IDayModel DayModel => DayTemplate;
		/// <summary>
		/// Expose the managed data model.
		/// </summary>
		public DayTemplate DayTemplate => _dayTemplate;
		/// <summary>
		/// The date of last modification.
		/// </summary>
		public override DateTime LmDate => DayTemplate.LmDate;
		/// <summary>
		/// Is the Template applied to monday.
		/// </summary>
		public bool Monday { get => DayTemplate.Weekdays[0]; set { DayTemplate.Weekdays[0] = value; OnPropertyChanged(nameof(Monday)); } }
		/// <summary>
		/// Is the Template applied to tuesday.
		/// </summary>
		public bool Tuesday { get => DayTemplate.Weekdays[1]; set { DayTemplate.Weekdays[1] = value; OnPropertyChanged(nameof(Tuesday)); } }
		/// <summary>
		/// Is the Template applied to wednesday.
		/// </summary>
		public bool Wednesday { get => DayTemplate.Weekdays[2]; set { DayTemplate.Weekdays[2] = value; OnPropertyChanged(nameof(Wednesday)); } }
		/// <summary>
		/// Is the Template applied to thursday.
		/// </summary>
		public bool Thursday { get => DayTemplate.Weekdays[3]; set { DayTemplate.Weekdays[3] = value; OnPropertyChanged(nameof(Thursday)); } }
		/// <summary>
		/// Is the Template applied to friday.
		/// </summary>
		public bool Friday { get => DayTemplate.Weekdays[4]; set { DayTemplate.Weekdays[4] = value; OnPropertyChanged(nameof(Friday)); } }
		/// <summary>
		/// Is the Template applied to saturday.
		/// </summary>
		public bool Saturday { get => DayTemplate.Weekdays[5]; set { DayTemplate.Weekdays[5] = value; OnPropertyChanged(nameof(Saturday)); } }
		/// <summary>
		/// Is the Template applied to sunday.
		/// </summary>
		public bool Sunday { get => DayTemplate.Weekdays[6]; set { DayTemplate.Weekdays[6] = value; OnPropertyChanged(nameof(Sunday)); } }
		/// <summary>
		/// The Name of the Template.
		/// </summary>
		public string? Name
		{
			get => DayTemplate.Desc;
			set
			{
				DayTemplate.Desc = value;
				OnPropertyChanged(nameof(Name));
			}
		}
		/// <summary>
		/// All Activities with the pending changes applied.
		/// </summary>
		public override List<ActivityViewModel> Activities => _activityViewModels.Where(vm => vm.WriteMode == WriteMode.Insert || vm.WriteMode == WriteMode.Update).ToList();
		/// <summary>
		/// All Tasks with the pending changes applied.
		/// </summary>
		public override List<TaskViewModel> Tasks => _taskViewModels.Where(vm => vm.WriteMode == WriteMode.Insert || vm.WriteMode == WriteMode.Update).ToList();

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
		/// Save all pending changes to the data model and contained items.
		/// </summary>
		public override void Save()
		{
			switch (WriteMode)
			{
				case WriteMode.Insert:
					DayTemplate.Insert(DayTemplate);
					break;
				case WriteMode.Update:
					DayTemplate.Update(DayTemplate);
					foreach (var activityViewModel in _activityViewModels) { activityViewModel.Save(null, DayTemplate.Id); }
					foreach (var taskViewModel in _taskViewModels) { taskViewModel.Save(null, DayTemplate.Id); }
					break;
				case WriteMode.Delete:
					DayTemplate.Delete(DayTemplate);
					foreach (var activityViewModel in _activityViewModels) { activityViewModel.Delete(); }
					foreach (var taskViewModel in _taskViewModels) { taskViewModel.Delete(); }
					break;
			}
		}

		#endregion

	}
}
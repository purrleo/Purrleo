//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Models;

namespace Purrleo.Applications.Diary.ViewModels.Entities.Goals
{
	/// <summary>
	/// Implements goal editor functionality.
	/// </summary>
	public class GoalViewModel : EntityViewModel
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the GoalViewModel class.
		/// </summary>
		/// <param name="goal">The managed data model</param>
		/// <param name="writeMode">The write action to execute on save.</param>
		public GoalViewModel(Goal goal, DateTime? keyDate, WriteMode writeMode = WriteMode.Update)
		{
			WriteMode = writeMode;
			_goal = goal;
			_keyDate = keyDate ?? DateTime.Today;
			_goalStepViewModels = _goal.GoalSteps.Select(goalStep => new GoalStepViewModel(goalStep, WriteMode.Update)).ToList();
			_checked = GoalStepViewModels.Where(vm => vm.Date == _keyDate).Count() > 0;
			OnPropertyChangedForAll();
		}

		#endregion

		#region members

		/// <summary>
		/// Is the Goal checked for the KeyDate.
		/// </summary>
		private bool _checked;
		/// <summary>
		/// The KeyDate to edit the goal width.
		/// </summary>
		private DateTime _keyDate;
		/// <summary>
		/// The managed data model.
		/// </summary>
		private Goal _goal;
		/// <summary>
		/// The contained GoalSteps loaded into their respective viewmodels.
		/// </summary>
		private List<GoalStepViewModel> _goalStepViewModels;
		/// <summary>
		/// The write action to execute on save.
		/// </summary>
		public override WriteMode WriteMode { get; set; }
		/// <summary>
		/// Expose the managed data model as IEntityModel.
		/// </summary>
		public override IEntityModel EntityModel => Goal;
		/// <summary>
		/// Expose the managed data model.
		/// </summary>
		public Goal Goal => _goal;
		/// <summary>
		/// The date of last modification.
		/// </summary>
		public override DateTime LmDate => Goal.LmDate;
		/// <summary>
		/// Is the KeyDate before the goals starting date.
		/// </summary>
		public bool Coming => _keyDate < BDate;
		/// <summary>
		/// Is the KeyDate before the goals ending date.
		/// </summary>
		public bool Over => _keyDate > EDate;
		/// <summary>
		/// Has the goal been completed.
		/// </summary>
		public bool Completed
		{
			get
			{
				if (HasAmount)
				{
					return GoalStepViewModels.Count == Amount && GoalStepViewModel == null;
				}
				if (HasQuantity)
				{
					return GoalStepViewModels.Sum(vm => vm.Quantity) == Quantity && GoalStepViewModel == null;
				}
				return false;
			}
		}
		/// <summary>
		/// Has the goal not been completed and is the goal over.
		/// </summary>
		public bool Failed => !Completed && Over;
		/// <summary>
		/// Is the goal active.
		/// </summary>
		public bool Running => !Completed && !Coming && !Over;
		/// <summary>
		/// The goals name.
		/// </summary>
		public string? Name
		{
			get => Goal.Desc;
			set
			{
				Goal.Desc = value;
				Changed = true;
				OnPropertyChanged(nameof(Name));
			}
		}
		/// <summary>
		/// The target amount to reach.
		/// </summary>
		public int? Amount
		{
			get => Goal.Amount;
			set
			{
				Goal.Amount = value;
				Changed = true;
				OnPropertyChanged(nameof(Amount));
			}
		}
		/// <summary>
		/// The target quantity to reach.
		/// </summary>
		public double? Quantity
		{
			get => Goal.Quantity;
			set
			{
				Goal.Quantity = value;
				Changed = true;
				OnPropertyChanged(nameof(Quantity));
				OnPropertyChanged(nameof(Progress));
			}
		}
		/// <summary>
		/// The goals starting date.
		/// </summary>
		public DateTime BDate
		{
			get => Goal.BDate;
			set
			{
				Goal.BDate = value;
				if (Goal.BDate < DateTime.Today)
				{
					Goal.BDate = DateTime.Today;
				}
				if (EDate < Goal.BDate.AddDays(1))
				{
					EDate = Goal.BDate.AddDays(1);
				}
				Changed = true;
				OnPropertyChanged(nameof(BDate));
			}
		}
		/// <summary>
		/// The goals ending date.
		/// </summary>
		public DateTime EDate
		{
			get => Goal.EDate;
			set
			{
				Goal.EDate = value;
				if (Goal.EDate < DateTime.Today.AddDays(1))
				{
					Goal.EDate = DateTime.Today.AddDays(1);
				}
				if (BDate > Goal.EDate.AddDays(-1))
				{
					BDate = Goal.EDate.AddDays(-1);
				}
				Changed = true;
				OnPropertyChanged(nameof(EDate));
			}
		}
		/// <summary>
		/// The type of goal.
		/// </summary>
		public int Type
		{
			get => Goal.Type;
			set
			{
				Goal.Type = value;
				Changed = true;
				OnPropertyChanged(nameof(Type));
			}
		}
		/// <summary>
		/// Is the goal an amount goal.
		/// </summary>
		public bool HasAmount => Goal.Amount != null;
		/// <summary>
		/// Is the goal a quantity goal.
		/// </summary>
		public bool HasQuantity
		{
			get => Goal.Quantity != null;
			set
			{
				if (value)
				{
					Goal.Quantity = 0.0;
					Goal.Amount = null;
				}
				else
				{
					Goal.Quantity = null;
					Goal.Amount = 1;
				}
				Changed = true;
				OnPropertyChanged(nameof(HasAmount));
				OnPropertyChanged(nameof(HasQuantity));
			}
		}
		/// <summary>
		/// String representation of the goals begin date.
		/// </summary>
		public string Begin => Goal.BDate.ToString("dd.MM.yyyy");
		/// <summary>
		/// String representation of the goals end date.
		/// </summary>
		public string End => Goal.EDate.ToString("dd.MM.yyyy");
		/// <summary>
		/// String representation of the goals progress.
		/// </summary>
		public string Completion
		{
			get
			{
				if (HasAmount && Amount != null)
				{
					return $"{GoalStepViewModels.Count} / {Amount}";
				}
				if (HasQuantity && Quantity != null)
				{
					return $"{GoalStepViewModels.Sum(vm => vm.Quantity ?? 0.0)} / {Quantity}";
				}
				return string.Empty;
			}
		}
		/// <summary>
		/// Progress multiplier.
		/// </summary>
		public double Progress
		{
			get
			{
				if (HasAmount && Amount != null)
				{
					return (double)GoalStepViewModels.Count / (double)Amount;
				}
				if (HasQuantity && Quantity != null)
				{
					return (double)GoalStepViewModels.Sum(vm => vm.Quantity ?? 0.0) / (double)Quantity;
				}
				return 0;
			}
		}
		/// <summary>
		/// Expose the GoalStepViewModelof the KeyDate.
		/// </summary>
		public GoalStepViewModel? GoalStepViewModel => GoalStepViewModels.Where(vm => vm.Date == _keyDate).FirstOrDefault();
		/// <summary>
		/// Does the Goal contain a GoalStep for the KeyDate.
		/// </summary>
		public bool Checked
		{
			get => _checked;
			set
			{
				if (_checked != value)
				{
					if (_checked)
					{
						var goalStepViewModel = GoalStepViewModel;
						if (goalStepViewModel != null)
						{
							goalStepViewModel.WriteMode = WriteMode.Delete;
						}
					}
					else
					{
						_goalStepViewModels.Add(new GoalStepViewModel(GoalStep.FromContext(Goal, _keyDate), WriteMode.Insert));
					}
					_checked = value;
					OnPropertyChangedForAll();
				}
			}
		}
		/// <summary>
		/// Does the Goal contain a GoalStep for the KeyDate and is a Quantity Goal.
		/// </summary>
		public bool EnterQuantity => Checked && HasQuantity;
		/// <summary>
		/// Quantity of the current GoalStep.
		/// </summary>
		public double? CheckedQuantity
		{
			get => GoalStepViewModel?.Quantity;
			set
			{
				if (GoalStepViewModel != null)
				{
					if (value != null)
					{
						GoalStepViewModel.Quantity = Math.ClampMax(value ?? 0, (Quantity ?? 0) - (GoalStepViewModels.Sum(vm => vm.Quantity ?? 0) - GoalStepViewModel.Quantity ?? 0));
						OnPropertyChangedForAll();
					}
				}
			}
		}
		/// <summary>
		/// All GoalSteps with the pending changes applied.
		/// </summary>
		public List<GoalStepViewModel> GoalStepViewModels => _goalStepViewModels.Where(vm => vm.WriteMode == WriteMode.Insert || vm.WriteMode == WriteMode.Update).ToList();

		#endregion

		#region methods

		/// <summary>
		/// Insert a new GoalStep.
		/// </summary>
		/// <param name="date">The date of the GoalStep.</param>
		public void InsertGoalStep(DateTime date) => _goalStepViewModels.Add(new GoalStepViewModel(GoalStep.FromContext(Goal, date), WriteMode.Update));
		/// <summary>
		/// Save all pending changes.
		/// </summary>
		public void Save()
		{
			switch (WriteMode)
			{
				case WriteMode.Insert:
					Goal.Insert(Goal);
					break;
				case WriteMode.Update:
					Goal.Update(Goal);
					foreach (var goalStepViewModel in _goalStepViewModels)
					{
						goalStepViewModel.Save(Goal.Id);
					}
					break;
				case WriteMode.Delete:
					Goal.Delete(Goal);
					break;
			}
		}

		#endregion

	}
}

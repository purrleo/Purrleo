using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Models;

namespace Purrleo.Applications.Diary.ViewModels.Entities.Goals
{
	public class GoalStepViewModel : EntityViewModel
	{
		private GoalStep _goalStep;
		public GoalStepViewModel(GoalStep goalStep, WriteMode writeMode = WriteMode.Update)
		{
			_goalStep = goalStep;
			WriteMode = writeMode;
			OnPropertyChangedForAll();
		}
		public override WriteMode WriteMode { get; set; }
		public override IEntityModel EntityModel => GoalStep;
		public GoalStep GoalStep => _goalStep;
		public override DateTime LmDate => GoalStep.LmDate;
		public double? Quantity
		{
			get => GoalStep.Quantity;
			set
			{
				GoalStep.Quantity = value;
				Changed = true;
				OnPropertyChanged(nameof(Quantity));
			}
		}
		public DateTime Date
		{
			get => GoalStep.Date;
			set
			{
				GoalStep.Date = value;
				Changed = true;
				OnPropertyChanged(nameof(Date));
			}
		}
		public void Save(int goaId)
		{
			switch (WriteMode)
			{
				case WriteMode.Insert:
					GoalStep.Insert(GoalStep, goaId);
					break;
				case WriteMode.Update:
					GoalStep.Update(GoalStep, goaId);
					break;
				case WriteMode.Delete:
					GoalStep.Delete(GoalStep, goaId);
					break;
			}
		}
	}
}

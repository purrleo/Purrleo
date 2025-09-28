using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Tools;
using System.Data;

namespace Purrleo.Applications.Diary.Models.Entities
{
	public class DayEntry : IEntityModel, IDayModel
	{
		public int Id { get; set; }
		public DateTime LmDate { get; set; }
		public DateTime Date { get; set; }
		public List<Activity> Activities { get; set; }
		public List<Task> Tasks { get; set; }
		public List<Text> Texts { get; set; }
		public List<Image> Images { get; set; }
		public List<GoalStep> GoalSteps { get; set; }
		public DayEntry(int id, DateTime lmDate, DateTime date, List<Activity> activities, List<Task> tasks, List<Text> texts, List<Image> images, List<GoalStep> goalSteps)
		{
			Id = id;
			LmDate = lmDate;
			Date = date;
			Activities = activities;
			Tasks = tasks;
			Texts = texts;
			Images = images;
			GoalSteps = goalSteps;
		}
		public static DayEntry FromDate(DateTime date)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.SelectDayEntry;
			cmd.Parameters.AddWithValue("$sysdate", DateTime.Now.ToString(Storage.DateFormat));
			cmd.Parameters.AddWithValue("$DyeDate", date.ToString(Storage.DateFormat));
			using (var reader = cmd.ExecuteReader())
			{
				if (reader.HasRows)
				{
					reader.Read();
					return FromContext(reader.GetInt32("DyeId"), DateTime.ParseExact(reader.GetString("DyeLmDate"), Storage.DateFormat, null), date);
				}
			}
			return Insert(date);
		}
		public static void Template(DayEntry dayEntry, DayTemplate dayTemplate)
		{
			dayEntry.Activities = dayTemplate.Activities;
			dayEntry.Tasks = dayTemplate.Tasks;
		}
		private static DayEntry Insert(DateTime date)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.InsertDayEntry;
			cmd.Parameters.AddWithValue("$sysdate", DateTime.Now.ToString(Storage.DateFormat));
			cmd.Parameters.AddWithValue("$DyeDate", date.ToString(Storage.DateFormat));
			using (var reader = cmd.ExecuteReader())
			{
				reader.Read();
				int id = reader.GetInt32("DyeId");
				var dayTemplate = DayTemplate.FromWeekday(date.DayOfWeek);
				if (dayTemplate != null)
				{
					foreach (var activity in dayTemplate.Activities)
					{
						activity.LmDate = DateTime.Now;
						Activity.Insert(activity, id, null);
					}
					foreach (var task in dayTemplate.Tasks)
					{
						task.LmDate = DateTime.Now;
						Task.Insert(task, id, null);
					}
				}
				return FromContext(id, DateTime.Now, date);
			}
		}
		private static DayEntry FromContext(int id, DateTime lmDate, DateTime date)
		{
			return new DayEntry
			(
				id,
				lmDate,
				date,
				Activity.FromIds(id, null),
				Task.FromIds(id, null),
				Text.FromId(id),
				Image.FromId(id),
				GoalStep.FromId(id)
			);
		}
	}
}
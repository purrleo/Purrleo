using Microsoft.Data.Sqlite;
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Tools;
using System.Data;

namespace Purrleo.Applications.Diary.Models.Entities
{
	public class GoalStep : IEntityModel
	{
		public int Id { get; set; }
		public DateTime LmDate { get; set; }
		public double? Quantity { get; set; }
		public DateTime Date { get; set; }
		public GoalStep(int id, DateTime lmDate, double? quantity, DateTime date)
		{
			Id = id;
			LmDate = lmDate;
			Quantity = quantity;
			Date = date;
		}
		public static GoalStep FromContext(Goal goal, DateTime date)
		{
			return new GoalStep
			(
				-1,
				DateTime.Now,
				goal.Quantity != null ? 0.0 : null,
				date
			);
		}
		public static List<GoalStep> FromId(int goaId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.SelectGoalSteps;
			cmd.Parameters.AddWithValue("$GosGoaId", goaId);
			var goalSteps = new List<GoalStep>();
			using (var reader = cmd.ExecuteReader())
			{
				while (reader.Read())
				{
					goalSteps.Add(new GoalStep
					(
						reader.GetInt32("GosId"),
						DateTime.ParseExact(reader.GetString("GosLmDate"), Storage.DateFormat, null),
						!reader.IsDBNull("GosQuantity") ? reader.GetDouble("GosQuantity") : null,
						DateTime.ParseExact(reader.GetString("GosDate"), Storage.DateFormat, null)
					));
				}
			}
			return goalSteps;
		}
		public static void Insert(GoalStep goalStep, int goaId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.InsertGoalStep;
			ExecuteNonQuery(cmd, goalStep, goaId);
		}
		public static void Update(GoalStep goalStep, int goaId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.UpdateGoalStep;
			ExecuteNonQuery(cmd, goalStep, goaId);
		}
		public static void Delete(GoalStep goalStep, int goaId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.DeleteGoalStep;
			ExecuteNonQuery(cmd, goalStep, goaId);
		}
		private static void ExecuteNonQuery(SqliteCommand cmd, GoalStep goalStep, int goaId)
		{
			cmd.Parameters.AddWithValue("$sysdate", DateTime.Now.ToString(Storage.DateFormat));
			cmd.Parameters.AddWithValue("$GosId", goalStep.Id);
			cmd.Parameters.AddWithValue("$GosQuantity", goalStep.Quantity != null ? goalStep.Quantity : DBNull.Value);
			cmd.Parameters.AddWithValue("$GosDate", goalStep.Date.ToString(Storage.DateFormat));
			cmd.Parameters.AddWithValue("$GosGoaId", goaId);
			cmd.ExecuteNonQuery();
		}
	}
}
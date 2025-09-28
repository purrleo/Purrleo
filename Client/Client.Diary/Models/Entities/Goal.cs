using Microsoft.Data.Sqlite;
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Tools;
using System.Data;

namespace Purrleo.Applications.Diary.Models.Entities
{
    public class Goal : IEntityModel
	{
        public int Id { get; set; }
        public DateTime LmDate { get; set; }
        public string? Desc { get; set; }
        public int? Amount { get; set; }
        public double? Quantity { get; set; }
        public DateTime BDate { get; set; }
        public DateTime EDate {  get; set; }
        public int Type { get; set; }
        public List<GoalStep> GoalSteps { get; set; }
        public Goal(int id, DateTime lmDate, string? desc, int? amount, double? quantity, DateTime bDate, DateTime eDate, int type, List<GoalStep> goalSteps)
        {
            Id = id;
            LmDate = lmDate;
            Desc = desc;
            Amount = amount;
            Quantity = quantity;
            BDate = bDate;
            EDate = eDate;
            Type = type;
            GoalSteps = goalSteps;
        }
        public static Goal FromContext(List<Goal> goals)
        {
            return new Goal
            (
                -1,
                DateTime.Now,
                $"Goal ({goals.Count})",
                1,
                null,
                DateTime.Today,
                DateTime.Today.AddDays(7),
                0,
                new List<GoalStep>()
            );
        }
        public static Goal FromId(int goaId)
        {
            var cmd = Storage.Connection.CreateCommand();
            cmd.CommandText = Queries.SelectGoals;
            cmd.Parameters.AddWithValue("$GoaId", goaId);
            using (var reader = cmd.ExecuteReader())
            {
                reader.Read();
                return Read(reader);
            }
        }
        public static List<Goal> All()
        {
            var cmd = Storage.Connection.CreateCommand();
            cmd.CommandText = Queries.SelectGoals;
            var goals = new List<Goal>();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    goals.Add(Read(reader));
                }
            }
            return goals;
        }
        private static Goal Read(SqliteDataReader reader)
        {
            int id = reader.GetInt32("GoaId");
            return new Goal
            (
                id,
                DateTime.ParseExact(reader.GetString("GoaLmDate"), Storage.DateFormat, null),
                !reader.IsDBNull("GoaDesc") ? reader.GetString("GoaDesc") : null,
                !reader.IsDBNull("GoaAmount") ? reader.GetInt32("GoaAmount") : null,
                !reader.IsDBNull("GoaQuantity") ? reader.GetDouble("GoaQuantity") : null,
                DateTime.ParseExact(reader.GetString("GoaBDate"), Storage.DateFormat, null),
                DateTime.ParseExact(reader.GetString("GoaEDate"), Storage.DateFormat, null),
                reader.GetInt32("GtyNo"),
                GoalStep.FromId(id)
			);
        }
        public static void Insert(Goal goal)
        {
            var cmd = Storage.Connection.CreateCommand();
            cmd.CommandText = Queries.InsertGoal;
            ExecuteNonQuery(cmd, goal);
        }
        public static void Delete(Goal goal)
        {
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.DeleteGoal;
			ExecuteNonQuery(cmd, goal);
		}
        public static void Update(Goal goal)
        {
            var cmd = Storage.Connection.CreateCommand();
            cmd.CommandText = Queries.UpdateGoal;
            ExecuteNonQuery(cmd, goal);
        }
        private static void ExecuteNonQuery(SqliteCommand cmd, Goal goal)
        {
            cmd.Parameters.AddWithValue("$sysdate", DateTime.Now.ToString(Storage.DateFormat));
            cmd.Parameters.AddWithValue("$GoaId", goal.Id);
			cmd.Parameters.AddWithValue("$GoaDesc", (goal.Desc != null && goal.Desc.Length > 0) ? goal.Desc : DBNull.Value);
			cmd.Parameters.AddWithValue("$GoaAmount", goal.Amount != null ? goal.Amount : DBNull.Value);
			cmd.Parameters.AddWithValue("$GoaQuantity", goal.Quantity != null ? goal.Quantity : DBNull.Value);
            cmd.Parameters.AddWithValue("$GoaBDate", goal.BDate.ToString(Storage.DateFormat));
            cmd.Parameters.AddWithValue("$GoaEDate", goal.EDate.ToString(Storage.DateFormat));
            cmd.Parameters.AddWithValue("$GtyNo", goal.Type);
            cmd.ExecuteNonQuery();
		}
    }
}
using Microsoft.Data.Sqlite;
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Tools;
using System.Data;

namespace Purrleo.Applications.Diary.Models.Entities
{
    public class Task : IEntityModel
	{
        public int Id { get; set; }
        public DateTime LmDate { get; set; }
        public string? Desc { get; set; }
        public bool Done { get; set; }
        public int Type { get; set; }
        public int Priority { get; set; }
        public Task(int id, DateTime lmDate, string? desc = null, bool done = false, int type = 0, int priority = 0)
        {
            Id = id;
            LmDate = lmDate;
            Desc = desc;
            Done = done;
            Type = type;
            Priority = priority;
        }
		public static Task FromContext(List<Task> tasks)
		{
			return new Task(-1,DateTime.Now,$"Task ({tasks.Count})");
		}
		public static List<Task> FromIds(int? dyeId, int? dtpId)
		{
			var command = Storage.Connection.CreateCommand();
			command.CommandText = Queries.SelectTasks;
			command.Parameters.AddWithValue("$TasDyeId", dyeId != null ? dyeId : DBNull.Value);
			command.Parameters.AddWithValue("$TasDtpId", dtpId != null ? dtpId : DBNull.Value);
			List<Task> tasks = new List<Task>();
			using (var reader = command.ExecuteReader())
			{
				while (reader.Read())
				{
					tasks.Add(new Task
					(
						reader.GetInt32("TasId"),
						DateTime.ParseExact(reader.GetString("TasLmDate"), Storage.DateFormat, null),
						!reader.IsDBNull("TasDesc") ? reader.GetString("TasDesc") : null,
						reader.GetString("TasDone") == "Y",
						reader.GetInt32("TtyNo"),
						reader.GetInt32("TprNo")
					));
				}
			}
			return tasks;
		}
		public static void Insert(Task task, int? dyeId, int? dtpId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.InsertTask;
			ExecuteNonQuery(cmd, task, dyeId, dtpId);
		}
		public static void Update(Task task, int? dyeId, int? dtpId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.UpdateTask;
			ExecuteNonQuery(cmd, task, dyeId, dtpId);
		}
		public static void Delete(Task task, int? dyeId, int? dtpId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.DeleteTask;
			ExecuteNonQuery(cmd, task, dyeId, dtpId);
		}
		private static void ExecuteNonQuery(SqliteCommand cmd, Task task, int? dyeId, int? dtpId)
		{
			cmd.Parameters.AddWithValue("$sysdate", DateTime.Now.ToString(Storage.DateFormat));
			cmd.Parameters.AddWithValue("$TasId", task.Id);
			cmd.Parameters.AddWithValue("$TasDesc", (task.Desc != null && task.Desc.Length > 0) ? task.Desc : DBNull.Value);
			cmd.Parameters.AddWithValue("$TasDone", task.Done ? "Y" : "N");
			cmd.Parameters.AddWithValue("$TtyNo", task.Type);
			cmd.Parameters.AddWithValue("$TprNo", task.Priority);
			cmd.Parameters.AddWithValue("$TasDyeId", dyeId != null ? dyeId : DBNull.Value);
			cmd.Parameters.AddWithValue("$TasDtpId", dtpId != null ? dtpId : DBNull.Value);
			cmd.ExecuteNonQuery();
		}
	}
}
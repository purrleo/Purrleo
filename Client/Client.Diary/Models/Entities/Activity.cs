using Microsoft.Data.Sqlite;
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Tools;
using System.Data;

namespace Purrleo.Applications.Diary.Models.Entities
{
    public class Activity : IEntityModel
    {
		public int Id { get; set; }
		public DateTime LmDate { get; set; }
		public string? SDesc { get; set; }
		public string? Desc { get; set; }
		public TimeSpan Begin { get; set; }
		public TimeSpan End { get; set; }
		public int Type { get; set; }
		public Activity(int id, DateTime lmDate, TimeSpan begin, TimeSpan end, string? sDesc = null, string? desc = null, int type = 0)
		{
			Id = id;
			LmDate = lmDate;
			SDesc = sDesc;
			Desc = desc;
			Begin = begin;
			End = end;
			Type = type;
		}
		public static Activity FromContext(List<Activity> activities)
		{
			return new Activity
			(
				-1,
				DateTime.Now,
				activities.Count > 0 ? activities.Max(a => a.End) : TimeSpan.FromSeconds(0),
				activities.Count > 0 ? activities.Max(a => a.End) : TimeSpan.FromSeconds(0),
				$"Activity ({activities.Count})"
			);
		}
		public static List<Activity> FromIds(int? dyeId, int? dtpId)
		{
			var command = Storage.Connection.CreateCommand();
			command.CommandText = Queries.SelectActivities;
			command.Parameters.AddWithValue("$ActDyeId", dyeId != null ? dyeId : DBNull.Value);
			command.Parameters.AddWithValue("$ActDtpId", dtpId != null ? dtpId : DBNull.Value);
			List<Activity> activities = new List<Activity>();
			using (var reader = command.ExecuteReader())
			{
				while (reader.Read())
				{
					activities.Add(new Activity
					(
						reader.GetInt32("ActId"),
						DateTime.ParseExact(reader.GetString("ActLmDate"), Storage.DateFormat, null),
						TimeSpan.FromSeconds(reader.GetInt32("ActBegin")),
						TimeSpan.FromSeconds(reader.GetInt32("ActEnd")),
						!reader.IsDBNull("ActSDesc") ? reader.GetString("ActSDesc") : null,
						!reader.IsDBNull("ActDesc") ? reader.GetString("ActDesc") : null,
						reader.GetInt32("AtyNo")
					));
				}
			}
			return activities;
		}
		public static void Insert(Activity activity, int? dyeId, int? dtpId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.InsertActivity;
			ExecuteNonQuery(cmd, activity, dyeId, dtpId);
		}
		public static void Update(Activity activity, int? dyeId, int? dtpId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.UpdateActivity;
			ExecuteNonQuery(cmd, activity, dyeId, dtpId);
		}
		public static void Delete(Activity activity, int? dyeId, int? dtpId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.DeleteActivity;
			ExecuteNonQuery(cmd, activity, dyeId, dtpId);
		}
		private static void ExecuteNonQuery(SqliteCommand cmd, Activity activity, int? dyeId, int? dtpId)
		{
			cmd.Parameters.AddWithValue("$sysdate", DateTime.Now.ToString(Storage.DateFormat));
			cmd.Parameters.AddWithValue("$ActId", activity.Id);
			cmd.Parameters.AddWithValue("$ActSDesc", (activity.SDesc != null && activity.SDesc.Length > 0) ? activity.SDesc : DBNull.Value);
			cmd.Parameters.AddWithValue("$ActDesc", (activity.Desc != null && activity.Desc.Length > 0) ? activity.Desc : DBNull.Value);
			cmd.Parameters.AddWithValue("$ActBegin", (int)activity.Begin.TotalSeconds);
			cmd.Parameters.AddWithValue("$ActEnd", (int)activity.End.TotalSeconds);
			cmd.Parameters.AddWithValue("$AtyNo", activity.Type);
			cmd.Parameters.AddWithValue("$ActDyeId", dyeId != null ? dyeId : DBNull.Value);
			cmd.Parameters.AddWithValue("$ActDtpId", dtpId != null ? dtpId : DBNull.Value);
			cmd.ExecuteNonQuery();
		}
	}
}
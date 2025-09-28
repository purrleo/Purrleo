using Microsoft.Data.Sqlite;
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Tools;
using System.Data;
using System.Diagnostics;

namespace Purrleo.Applications.Diary.Models.Entities
{
	public class DayTemplate : IEntityModel, IDayModel
	{
		public int Id { get; set; }
		public DateTime LmDate { get; set; }
		public string? Desc { get; set; }
		public List<bool> Weekdays { get; set; }
		public List<Activity> Activities { get; set; }
		public List<Task> Tasks { get; set; }
		public DayTemplate(int id, DateTime lmDate, string? desc, List<bool> weekdays, List<Activity> activities, List<Task> tasks)
		{
			Id = id;
			LmDate = lmDate;
			Desc = desc;
			Weekdays = weekdays;
			Activities = activities;
			Tasks = tasks;
		}
		public static DayTemplate FromContext(List<DayTemplate> dayTemplates)
		{
			return new DayTemplate
			(
				-1,
				DateTime.Now,
				$"Template ({dayTemplates.Count})",
				Enumerable.Repeat(false, 7).ToList(),
				new List<Activity>(),
				new List<Task>()
			);
		}
		public static DayTemplate FromId(int dtpId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.SelectDayTemplate;
			cmd.Parameters.AddWithValue("$DtpId", dtpId);
			using (var reader = cmd.ExecuteReader())
			{
				reader.Read();
				return Read(reader);
			}
		}
		public static DayTemplate? FromWeekday(DayOfWeek dayOfWeek)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.SelectWeekdayTemplate;
			cmd.Parameters.AddWithValue("$WdyNo", (int)dayOfWeek != 0 ? (int)dayOfWeek : 7);
			using (var reader = cmd.ExecuteReader())
			{
				if (reader.HasRows)
				{
					reader.Read();
					return Read(reader);
				}
			}
			return null;
		}
		public static List<DayTemplate> All()
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.SelectDayTemplates;
			var dayTemplates = new List<DayTemplate>();
			using (var reader = cmd.ExecuteReader())
			{
				while (reader.Read())
				{
					dayTemplates.Add(Read(reader));
				}
			}
			return dayTemplates;
		}
		public static void Insert(DayTemplate dayTemplate)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.InsertDayTemplate;
			ExecuteNonQuery(cmd, dayTemplate);
		}
		public static void Update(DayTemplate dayTemplate)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.UpdateDayTemplate;
			ExecuteNonQuery(cmd, dayTemplate);
		}
		public static void Delete(DayTemplate dayTemplate)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.DeleteDayTemplate;
			ExecuteNonQuery(cmd, dayTemplate);
		}
		private static DayTemplate Read(SqliteDataReader reader)
		{
			int id = reader.GetInt32("DtpId");
			string weekdayString = reader.GetString("Weekdays");
			var weekdays = new List<bool>();
			for (int i0 = 0; i0 < weekdayString.Length; i0++)
			{
				weekdays.Add(weekdayString[i0] == 'Y');
			}
			return new DayTemplate
			(
				id,
				DateTime.ParseExact(reader.GetString("DtpLmDate"), Storage.DateFormat, null),
				!reader.IsDBNull("DtpDesc") ? reader.GetString("DtpDesc") : null,
				weekdays,
				Activity.FromIds(null, id),
				Task.FromIds(null, id)
			);
		}
		private static void ExecuteNonQuery(SqliteCommand cmd, DayTemplate dayTemplate)
		{
			cmd.Parameters.AddWithValue("$sysdate", DateTime.Now.ToString(Storage.DateFormat));
			cmd.Parameters.AddWithValue("$DtpId", dayTemplate.Id);
			cmd.Parameters.AddWithValue("$DtpDesc", (dayTemplate.Desc != null && dayTemplate.Desc.Length > 0) ? dayTemplate.Desc : DBNull.Value);
			cmd.Parameters.AddWithValue("$Weekdays", string.Concat(dayTemplate.Weekdays.Select(v => v ? 'Y' : 'N')));
			cmd.ExecuteNonQuery();
		}
	}
}
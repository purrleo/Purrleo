using Microsoft.Data.Sqlite;
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Tools;
using System.Data;

namespace Purrleo.Applications.Diary.Models.Entities
{
    public class Text : IEntityModel
	{
        public int Id { get; set; }
        public DateTime LmDate { get; set; }
        public string? Desc { get; set; }
        public string? Content { get; set; }
        public Text(int id, DateTime lmDate, string? desc, string? content = null)
        {
            Id = id;
            LmDate = lmDate;
            Desc = desc;
            Content = content;
        }
		public static Text FromContext(List<Text> texts)
		{
			return new Text(-1,DateTime.Now,$"Text ({texts.Count()})");
		}
		public static List<Text> FromId(int dyeId)
		{
			var command = Storage.Connection.CreateCommand();
			command.CommandText = Queries.SelectTexts;
			command.Parameters.AddWithValue("$TexDyeId", dyeId);
			List<Text> texts = new List<Text>();
			using (var reader = command.ExecuteReader())
			{
				while (reader.Read())
				{
					texts.Add(new Text
					(
						reader.GetInt32("TexId"),
						DateTime.ParseExact(reader.GetString("TexLmDate"), Storage.DateFormat, null),
						!reader.IsDBNull("TexDesc") ? reader.GetString("TexDesc") : null,
						!reader.IsDBNull("TexContent") ? reader.GetString("TexContent") : null
					));
				}
			}
			return texts;
		}
		public static void Insert(Text text, int dyeId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.InsertText;
			ExecuteNonQuery(cmd, text, dyeId);
		}
		public static void Update(Text text, int dyeId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.UpdateText;
			ExecuteNonQuery(cmd, text, dyeId);
		}
		public static void Delete(Text text, int dyeId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.DeleteText;
			ExecuteNonQuery(cmd, text, dyeId);
		}
		private static void ExecuteNonQuery(SqliteCommand cmd, Text text, int dyeId)
		{
			cmd.Parameters.AddWithValue("$sysdate", DateTime.Now.ToString(Storage.DateFormat));
			cmd.Parameters.AddWithValue("$TexId", text.Id);
			cmd.Parameters.AddWithValue("$TexDesc", (text.Desc != null && text.Desc.Length > 0) ? text.Desc : DBNull.Value);
			cmd.Parameters.AddWithValue("$TexContent", (text.Content != null && text.Content.Length > 0) ? text.Content : DBNull.Value);
			cmd.Parameters.AddWithValue("$TexDyeId", dyeId);
			cmd.ExecuteNonQuery();
		}
	}
}
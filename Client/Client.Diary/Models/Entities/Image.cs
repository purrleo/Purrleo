using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.Tools;
using Microsoft.Data.Sqlite;
using System.Data;

namespace Purrleo.Applications.Diary.Models.Entities
{
	public class Image : IEntityModel
	{
		public int Id { get; set; }
		public DateTime LmDate { get; set; }
		public int No { get; set; }
		public byte[] Data { get; set; }
		public string Extension { get; set; }
		public Image(int id, DateTime lmDate, int no, byte[] data, string extension)
		{
			Id = id;
			LmDate = lmDate;
			No = no;
			Data = data;
			Extension = extension;
		}
		public static Image FromContext(List<Image> images, string path)
		{
			return new Image
			(
				-1,
				DateTime.Now,
				images.Count > 0 ? images.Max(i => i.No + 1) : 1,
				File.ReadAllBytes(path),
				Path.GetExtension(path)
			);
		}
		public static List<Image> FromId(int dyeId)
		{
			var command = Storage.Connection.CreateCommand();
			command.CommandText = Queries.SelectImages;
			command.Parameters.AddWithValue("$ImgDyeId", dyeId);
			List<Image> images = new List<Image>();
			using (var reader = command.ExecuteReader())
			{
				while (reader.Read())
				{
					var blob = new SqliteBlob(Storage.Connection, "PurrImages", "ImgData", reader.GetInt32("ImgId"));
					byte[] data = new byte[blob.Length];
					blob.Read(data, 0, data.Length);
					images.Add(new Image
					(
						reader.GetInt32("ImgId"),
						DateTime.ParseExact(reader.GetString("ImgLmDate"), Storage.DateFormat, null),
						reader.GetInt32("ImgNo"),
						data,
						reader.GetString("ImfSDesc")
					));
				}
			}
			return images;
		}
		public static void Insert(Image image, int dyeId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.InsertImage;
			cmd.Parameters.AddWithValue("$sysdate", DateTime.Now.ToString(Storage.DateFormat));
			cmd.Parameters.AddWithValue("$ImgId", image.Id);
			cmd.Parameters.AddWithValue("$ImgNo", image.No);
			cmd.Parameters.AddWithValue("$ImgDataLength", image.Data.Length);
			cmd.Parameters.AddWithValue("$ImfSDesc", image.Extension);
			cmd.Parameters.AddWithValue("$ImgDyeId", dyeId);
			long? id = (long?)cmd.ExecuteScalar();
			if (id != null)
			{
				var blob = new SqliteBlob(Storage.Connection, "PurrImages", "ImgData", (long)id);
				blob.Write(image.Data, 0, image.Data.Length);
			}
		}
		public static void Delete(Image image, int dyeId)
		{
			var cmd = Storage.Connection.CreateCommand();
			cmd.CommandText = Queries.DeleteImage;
			cmd.Parameters.AddWithValue("$ImgId", image.Id);
			cmd.ExecuteNonQuery();
		}
	}
}

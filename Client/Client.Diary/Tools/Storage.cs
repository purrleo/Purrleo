using Microsoft.Data.Sqlite;
using Purrleo.Applications.Diary.ViewModels;
using System.Reflection;
using System.Resources;
using System.Xml;

namespace Purrleo.Applications.Diary.Tools
{
	public static class Storage
	{
		private const string Path = "C:\\Users\\User\\Desktop\\storage.db";
		public static SqliteConnection Connection { get; private set; }
		static Storage()
		{
			Connection = new SqliteConnection(new SqliteConnectionStringBuilder()
			{
				DataSource = Path,
				Mode = SqliteOpenMode.ReadWriteCreate
			}
			.ToString());
		}
		public static string DateFormat => "dd.MM.yyyy HH:mm:ss";
		public static void Initialize()
		{
			bool initializeStorage = !File.Exists(Path);
			Connection.Open();
			if (initializeStorage)
			{
				var cmd = Connection.CreateCommand();
				cmd.CommandText = Queries.InitializeStorage;
				cmd.Parameters.AddWithValue("$sysdate", DateTime.Now.ToString(DateFormat));
				cmd.ExecuteNonQuery();
			}
		}
		public static void ResetLocal()
		{
			Connection.Close();
			File.Delete(Path);
			Initialize();
		}
		public static async Task SyncLocal(SettingsViewModel settingsViewModel)
		{
			var use = settingsViewModel.Email;
			var pwd = settingsViewModel.Password;
		}
		public static async Task SyncRemote(SettingsViewModel settingsViewModel)
		{
			using (var client = new HttpClient())
			{
				byte[] fileData = null;
				using (var content = new ByteArrayContent(fileData))
				{
					HttpResponseMessage response = await client.PostAsync("abc.com", content);
					response.EnsureSuccessStatusCode();
					string responseBody = await response.Content .ReadAsStringAsync();
				}
			}
		}
		public static async Task<bool> DeleteRemote()
		{
			return false;
		}
	}
}
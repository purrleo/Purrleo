using Newtonsoft.Json.Linq;
using Purrleo.Applications.Diary.Models;
using System.Security.Cryptography.X509Certificates;

namespace Purrleo.Applications.Diary.ViewModels
{
	public class SettingsViewModel
	{
		private const string FileName = "settings.json";
		public SettingsViewModel()
		{

		}
		public JObject Data
		{
			get => JObject.Parse(File.ReadAllText($"{FileSystem.AppDataDirectory}\\{FileName}"));
			set
			{
				File.WriteAllText($"{FileSystem.AppDataDirectory}\\{FileName}", value.ToString());
			}
		}
		public Language Language
		{
			get => (Language)(((int?)Data["language"]) ?? 0);
			set
			{
				var data = Data;
				data["language"] = (int)value;
				SetLanguage(value);
				Data = data;
			}
		}
		public Theme Theme
		{
			get => (Theme)(((int?)Data["theme"]) ?? 0);
			set
			{
				var data = Data;
				data["theme"] = (int)value;
				SetTheme(value);
				Data = data;
			}
		}
		public string? Email
		{
			get => (string?)Data["use"];
			set
			{
				var data = Data;
				data["use"] = value;
				Data = data;
			}
		}
		public string? Password
		{
			get => (string?)Data["pwd"];
			set
			{
				var data = Data;
				data["pwd"] = value;
				Data = data;
			}
		}
		public bool LoggedIn => Email != null && Password != null;
		public void SetTheme(Theme theme)
		{

		}
		public void SetLanguage(Language language)
		{

		}

	}
}
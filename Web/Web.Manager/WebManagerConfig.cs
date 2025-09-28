//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp;
using Purrleo.Database.Models.FoundationData;
using Purrleo.Extensions.Enum;
using System.IO;

namespace Purrleo.Web.Manager
{
	/// <summary>
	/// ResourceProvider implementation.
	/// </summary>
	public class WebManagerConfig : WPFAppConfig
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="WebManagerConfig"/> class.
		/// </summary>
		public WebManagerConfig() : base(typeof(WebManagerObject)) { }

		#endregion

		#region members

		/// <summary>
		/// Gets the InstanceProfilesFilePath.
		/// </summary>
		public string InstanceProfilesFilePath => Path.Combine(AppDataDirectory, GetConfigValue<string>(AppConfigResource, "InstanceProfilesFileName"));

		/// <summary>
		/// Gets the Language.
		/// </summary>
		public override Language Language => EnumExtensions.FromStringValue<Language>(GetSettingsValue("Settings/Language"));

		#endregion

	}
}
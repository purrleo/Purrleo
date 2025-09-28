//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
namespace Purrleo.Core.App.Config
{
	/// <summary>
	/// Implements sub-object config functionality.
	/// </summary>
	public abstract class ConfigObject
	{

		#region constrcutors

		/// <summary>
		/// Initializes a new instance of the <see cref="ConfigObject"/> class.
		/// </summary>
		/// <param name="appConfig">AppConfig</param>
		public ConfigObject(AppConfig appConfig)
		{
			AppConfig = appConfig;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the AppConfig.
		/// </summary>
		protected AppConfig AppConfig { get; }

		#endregion

	}
}
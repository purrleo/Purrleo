//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Modules.Error;

namespace Purrleo.Core.App
{
    /// <summary>
    /// Base class for any purrleo application object.
    /// </summary>
    public abstract class AppObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the AppHandler class.
		/// </summary>
		/// <param name="config">ResourceProvider Implementation</param>
		public AppObject(AppConfig config)
		{
			AppConfig = config;
			ErrorHandler = new ErrorHandler(config.AppDataDirectory, config.AppErrorLogDirectory);
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the AppConfig resource provider implementation.
		/// </summary>
		private AppConfig AppConfig { get; }

		/// <summary>
		/// Gets the Author of the Application.
		/// </summary>
		public virtual string Author
		{
			get
			{
				return AppConfig.AppAuthor;
			}
		}

		/// <summary>
		/// Gets the ErrorHandler.
		/// </summary>
		public ErrorHandler ErrorHandler { get; }

		/// <summary>
		/// Gets the application icon as a loaded memory stream.
		/// </summary>
		public byte[] Icon
		{
			get
			{
				return AppConfig.AppIcon;
			}
		}

		/// <summary>
		/// Gets or sets the initialized state
		/// </summary>
		public bool Initialized { get; protected set; }

		/// <summary>
		/// Gets the Name of the application
		/// </summary>
		public string Name
		{
			get
			{
				return AppConfig.AppName;
			}
		}

		/// <summary>
		/// Gets the publisher of the application
		/// </summary>
		public virtual string Publisher
		{
			get
			{
				return AppConfig.AppPublisher;
			}
		}

		/// <summary>
		/// Gets the version of the application
		/// </summary>
		public string Version
		{
			get
			{
				return AppConfig.AppVersion;
			}
		}

		#endregion

		#region methods

		/// <summary>
		/// Initializes the application
		/// </summary>
		public virtual void Initialize()
		{
			Initialized = true;
		}

		#endregion

	}
}
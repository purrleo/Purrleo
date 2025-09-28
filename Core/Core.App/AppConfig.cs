//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.IO;
using System.Reflection;
using System.Resources;
using System.Xml;
using System;

namespace Purrleo.Core.App
{
    /// <summary>
    /// Implements basic app configuration functionality.
    /// </summary>
    public abstract class AppConfig
    {

		#region constants

		/// <summary>
		/// Embedded app configuration resource file.
		/// </summary>
		protected const string AppConfigResource = "app_config";

		/// <summary>
		/// Embedded app icon file.
		/// </summary>
		protected const string AppIconFile = "app_icon.ico";

		/// <summary>
		/// Embedded default settings file.
		/// </summary>
		protected const string DefaultSettingsFile = "default_settings.xml";
        
        #endregion

        #region constructors

        /// <summary>
        /// Initializes a new instance of the AppConfig class.
        /// </summary>
        /// <param name="type">Application type</param>
        /// <exception cref="InvalidOperationException"/>
        public AppConfig(Type type)
        {
            if (!type.IsSubclassOf(typeof(AppObject)))
            {
                throw new InvalidOperationException($"The type {type.FullName} is not a valid type for an application configuration!");
            }
            Assembly = type.Assembly;
        }

		#endregion

		#region resource access methods

		/// <summary>
		/// Gets a setting from the settings file.
		/// </summary>
		/// <param name="xmlPath">Xml node</param>
		/// <returns>Settings value</returns>
		/// <exception cref="NotImplementedException"/>
		public string GetSettingsValue(string xmlPath)
        {
			using (MemoryStream memoryStream = new MemoryStream(SettingsFile))
			{
				XmlDocument settings = new XmlDocument();
				settings.Load(memoryStream);
				XmlNode? xmlNode = settings.SelectSingleNode(xmlPath);
				if (xmlNode == null)
				{
					throw new NotImplementedException($"The xml-path '{xmlPath}' in the settings-file '{SettingsFilePath}' could not be loaded!");
				}
				return xmlNode.InnerText;
			}
		}

        /// <summary>
        /// Gets a resource value from a configuration resource file.
        /// </summary>
        /// <param name="file">Resource file</param>
        /// <param name="key">Resource value key</param>
        /// <returns>Resource value</returns>
        /// <exception cref="NotImplementedException"/>
        protected T GetConfigValue<T>(string file, string key)
        {
			ResourceManager? resourceManager;
			try
			{
				resourceManager = new ResourceManager($"{AssemblyConfigNameSpace}.{file}", Assembly);
			}
			catch
			{
				throw new NotImplementedException($"The embedded resource {file} has not been correctly implemented in the configuration of {Assembly.FullName}!");
			}
			if (resourceManager == null)
			{
				throw new NotImplementedException($"The embedded resource {file} has not been correctly implemented in the configuration of {Assembly.FullName}!");
			}
			T? value;
			try
			{
				value = (T?)resourceManager?.GetObject(key);
			}
			catch
			{
				throw new NotImplementedException($"The resource {file}.{key}, with type {typeof(T)}, has not been correctly implemented in the Assembly: {Assembly.FullName}!");
			}
            if (value == null)
            {
                throw new NotImplementedException($"The resource {file}.{key}, with type {typeof(T)}, has not been correctly implemented in the Assembly: {Assembly.FullName}!");
            }
            return value;
        }

        /// <summary>
        /// Gets an embedded configuration file.
        /// </summary>
        /// <param name="file">Resource file</param>
        /// <returns>Resource file</returns>
        /// <exception cref="NotImplementedException"/>
        protected byte[] GetConfigFile(string file)
        {
            using (Stream? resourceStream = Assembly.GetManifestResourceStream($"{AssemblyConfigNameSpace}.{file}"))
            {
                if (resourceStream == null)
                {
                    throw new NotImplementedException($"The resource {file} has not been implemented in the configuration of {Assembly.FullName}!");
                }
				using var ms = new MemoryStream();
				resourceStream.CopyTo(ms);
				return ms.ToArray();
			}
        }

		#endregion

		#region basic config properties

		/// <summary>
		/// Gets the Assembly.
		/// </summary>
		protected Assembly Assembly { get; }

		/// <summary>
		/// Gets the AssemblyConfigNameSpace.
		/// </summary>
		protected string AssemblyConfigNameSpace
		{
			get
			{
				string? assemblyName = Assembly.GetName().Name;
				if (assemblyName == null)
				{
					throw new NotImplementedException();
				}
				return $"{assemblyName}.Config";
			}
		}

		/// <summary>
		/// Gets the AppAuthor.
		/// </summary>
		public string AppAuthor => GetConfigValue<string>(AppConfigResource, nameof(AppAuthor));
		/// <summary>
		/// Gets the AppDataDirectory.
		/// </summary>
		public string AppDataDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppPublisher, AppName);

		/// <summary>
		/// Gets the AppIcon.
		/// </summary>
		public byte[] AppIcon => GetConfigFile(AppIconFile);

		/// <summary>
		/// Gets the AppName.
		/// </summary>
		public string AppName => GetConfigValue<string>(AppConfigResource, nameof(AppName));

		/// <summary>
		/// Gets the AppPublisher.
		/// </summary>
		public string AppPublisher => GetConfigValue<string>(AppConfigResource, nameof(AppPublisher));

		/// <summary>
		/// Gets the AppRootDirectory.
		/// </summary>
		public string AppRootDirectory => AppContext.BaseDirectory;

		/// <summary>
		/// Gets the AppVersion.
		/// </summary>
		public string AppVersion => GetConfigValue<string>(AppConfigResource, nameof(AppVersion));

		/// <summary>
		/// Gets the ErrorLogDirectory.
		/// </summary>
		public string AppErrorLogDirectory => GetConfigValue<string>(AppConfigResource, nameof(AppErrorLogDirectory));

		/// <summary>
		/// Gets the settings filepath.
		/// </summary>
		private string SettingsFilePath => Path.Combine(AppDataDirectory, $"settings.xml");

		/// <summary>
		/// Gets or sets the settings file.
		/// </summary>
		public byte[] SettingsFile
		{
			get
			{
				byte[] file;
				try
				{
					file = File.ReadAllBytes(SettingsFilePath);
				}
				catch (DirectoryNotFoundException)
				{
					file = GetConfigFile(DefaultSettingsFile);
					Directory.CreateDirectory(AppDataDirectory);
					File.WriteAllBytes(SettingsFilePath, file);
				}
				catch (FileNotFoundException)
				{
					file = GetConfigFile(DefaultSettingsFile);
					File.WriteAllBytes(SettingsFilePath, file);
				}
				return file;
			}
			set
			{
				File.WriteAllBytes(SettingsFilePath, value);
			}
		}

		#endregion

	}
}
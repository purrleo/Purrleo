//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp;
using Purrleo.Web.Manager.Views;
using System.Resources;
using System.Windows;
using System;

namespace Purrleo.Web.Manager
{
	/// <summary>
	/// Implements WebManager application functionality.
	/// </summary>
	public class WebManagerObject : WPFAppObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the WPFAppObject class.
		/// </summary>
		/// <param name="config">Web-Manager configuration</param>
		public WebManagerObject(WebManagerConfig config) : base(config)
		{
			WebManagerConfig = config;
			App = new System.Windows.Application();
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the <see cref="Application"/> instance.
		/// </summary>
		public override System.Windows.Application App { get; }

		/// <summary>
		/// ResourceManager for language specific resource texts.
		/// </summary>
		private ResourceManager? _rtManager;

		/// <summary>
		/// Gets the RTManager.
		/// </summary>
		public override ResourceManager RTManager
		{
			get
			{
				if (_rtManager == null)
				{
					_rtManager = new ResourceManager($"{GetType().Assembly.GetName().Name}.Localization.resource_texts", GetType().Assembly);
				}
				return _rtManager;
			}
		}

		/// <summary>
		/// Gets the InstanceProfilesFilePath.
		/// </summary>
		public string InstanceProfilesFilePath
		{
			get
			{
				return WebManagerConfig.InstanceProfilesFilePath;
			}
		}

		/// <summary>
		/// Gets the WebManagerConfig.
		/// </summary>
		private WebManagerConfig WebManagerConfig { get; }

		#endregion

		#region app methods

		/// <summary>
		/// Run the application.
		/// </summary>
		/// <param name="args">Command line arguments</param>
		public override void Run(string[] args)
		{
			base.Run(args);
			App.Resources.MergedDictionaries.Add(
				new ResourceDictionary
				{
					Source = new Uri("pack://application:,,,/Purrleo.Web.Manager;component/Resources/styles/controls.xaml", UriKind.Absolute)
				}
			);
			App.Resources.MergedDictionaries.Add(
				new ResourceDictionary
				{
					Source = new Uri("pack://application:,,,/Purrleo.Web.Manager;component/Resources/variables/colors_light.xaml", UriKind.Absolute)
				}
			);
			MainWindow mainWindow = new MainWindow();
			App.Run(mainWindow);
		}

		#endregion

	}
}
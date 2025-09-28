//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App;
using Purrleo.Extensions.Enum;
using System.Globalization;
using System.Resources;
using System.Windows;
using System;

namespace Purrleo.Core.WPFApp
{
    /// <summary>
    /// Implements WPF application specific functionality.
    /// </summary>
    public abstract class WPFAppObject : AppObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the WPFAppObject class.
		/// </summary>
		/// <param name="config">ResourceProvider implementation</param>
		public WPFAppObject(WPFAppConfig config) : base(config)
		{
			WPFApp.Object = this;
			WPFAppConfig = config;
			SetCultureInterface();
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the <see cref="Application"/> instance.
		/// </summary>
		public abstract System.Windows.Application App { get; }

		/// <summary>
		/// Gets the RTManager.
		/// </summary>
		public abstract ResourceManager RTManager { get; }

		/// <summary>
		/// Gets the WPFAppConfig.
		/// </summary>
		private WPFAppConfig WPFAppConfig { get; }

		#endregion

		#region methods

		/// <summary>
		/// Run the application.
		/// </summary>
		/// <param name="args">Command line arguments</param>
		public virtual void Run(string[] args)
		{
			App.Resources.MergedDictionaries.Add(
				new ResourceDictionary
				{
					Source = new Uri("pack://application:,,,/Purrleo.Core.WPFApp;component/Resources/styles/layout_base.xaml", UriKind.Absolute)
				}
			);
			App.Resources.MergedDictionaries.Add(
				new ResourceDictionary
				{
					Source = new Uri("pack://application:,,,/Purrleo.Core.WPFApp;component/Resources/styles/controls_base.xaml", UriKind.Absolute)
				}
			);
			SetSpacing();
		}

		/// <summary>
		/// Set the .net culture interface to the culture of the configuration.
		/// </summary>
		public void SetCultureInterface()
		{
			CultureInfo culture = new CultureInfo(WPFAppConfig.Language.ToStringValue());
			CultureInfo.CurrentCulture = culture;
			CultureInfo.CurrentUICulture = culture;
			CultureInfo.DefaultThreadCurrentCulture = culture;
			CultureInfo.DefaultThreadCurrentUICulture = culture;
		}

		/// <summary>
		/// Calculates spacing based on a code and zoom factor
		/// </summary>
		/// <param name="code">Spacing code</param>
		/// <param name="factor">Zoom factor</param>
		/// <returns></returns>
		public double GetSpacing(char code, double factor)
		{
			return (code switch
			{
				'S' => 5,
				'M' => 10,
				'L' => 20,
				_ => 0
			}) * factor;
		}

		/// <summary>
		/// Declares and sets dynamic spacing variables for xaml markup.
		/// </summary>
		/// <param name="factor">Zoom factor</param>
		public virtual void SetSpacing(double factor = 1)
		{

			// Font Sizes
			App.Resources["FontSize10"] = 10 * factor;
			App.Resources["FontSize20"] = 12 * factor;
			App.Resources["FontSize30"] = 16 * factor;
			App.Resources["FontSize40"] = 18 * factor;
			App.Resources["FontSize50"] = 20 * factor;
			App.Resources["FontSize60"] = 24 * factor;
			App.Resources["FontSize70"] = 32 * factor;
			App.Resources["FontSize80"] = 36 * factor;

			// Spacings
			App.Resources["Spacing_S"] = new Thickness(GetSpacing('S', factor));
			App.Resources["Spacing_M"] = new Thickness(GetSpacing('M', factor));
			App.Resources["Spacing_L"] = new Thickness(GetSpacing('L', factor));

			// Spacing combinations
			char[] spacingCodes = { '0', 'S', 'M', 'L' };
			foreach (char c0 in spacingCodes)
			{
				foreach (char c1 in spacingCodes)
				{
					foreach (char c2 in spacingCodes)
					{
						foreach (char c3 in spacingCodes)
						{
							App.Resources[$"Spacing_{c0}{c1}{c2}{c3}"] = new Thickness()
							{
								Left = GetSpacing(c0, factor),
								Top = GetSpacing(c1, factor),
								Right = GetSpacing(c2, factor),
								Bottom = GetSpacing(c3, factor),
							};
						}
					}
				}
			}

			// Icons
			App.Resources["IconSmall"] = 24 * factor;
			App.Resources["IconMedium"] = 36 * factor;
			App.Resources["IconLarge"] = 48 * factor;

		}

		#endregion

	}
}
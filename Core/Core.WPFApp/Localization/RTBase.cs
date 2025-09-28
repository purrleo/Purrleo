//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Windows.Markup;
using System;

namespace Purrleo.Core.WPFApp.Localization
{
	/// <summary>
	/// Generic Markup extension for language specfic resource texts.
	/// </summary>
	public abstract class RTBase : MarkupExtension
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="RTBase"/> class.
		/// </summary>
		public RTBase() { }

		/// <summary>
		/// Initializes a new instance of the <see cref="RTBase"/> class.
		/// </summary>
		/// <param name="key"></param>
		public RTBase(string key)
		{
			Key = key;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the Key.
		/// </summary>
		public string Key { get; set; }

		#endregion

		#region overriden methods

		/// <summary>
		/// Gets a resource from the dedicated resource file
		/// </summary>
		/// <param name="serviceProvider"></param>
		/// <returns></returns>
		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			if (string.IsNullOrEmpty(Key))
			{
				return string.Empty;
			}
			return WPFApp.GetResourceText(Key);
		}

		#endregion

	}

}

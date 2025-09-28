//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp.Localization;
using System.Windows.Markup;

namespace Purrleo.Web.Manager.Localization
{

	/// <summary>
	/// Markup extension implementation for language specfic resource texts.
	/// </summary>
	[MarkupExtensionReturnType(typeof(string))]
	public sealed class RT : RTBase
	{

		#region constructors

		public RT() : base() { }
		public RT(string key) : base(key) { }

		#endregion

		#region methods

		/// <summary>
		/// Wrapper method for c#-code.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		public static string FromKey(string key)
		{
			RT rt = new RT(key);
			return (string)rt.ProvideValue(null);
		}

		#endregion

	}
}
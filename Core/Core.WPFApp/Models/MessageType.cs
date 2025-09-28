//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp.Views;
using Purrleo.Extensions.Enum;

namespace Purrleo.Core.WPFApp.Models
{
    /// <summary>
    /// Defines types of messages for <see cref="MessageWindow"/>.
    /// </summary>
	public enum MessageType
    {

		/// <summary>Success</summary>
		[StringValue("success_icon.png")]
		Success,

		/// <summary>Information</summary>
		[StringValue("information_icon.png")]
		Information,

		/// <summary>Warning</summary>
		[StringValue("warning_icon.png")]
		Warning,

		/// <summary>Error</summary>
		[StringValue("error_icon.png")]
		Error

	}
}

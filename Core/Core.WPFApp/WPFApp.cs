//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp.Models;
using Purrleo.Core.WPFApp.Views;
using System;

namespace Purrleo.Core.WPFApp
{
	/// <summary>
	/// Implements static access for an WPF-Application.
	/// </summary>
	public static class WPFApp
	{

		#region members

		/// <summary>
		/// Static reference to the <see cref="WPFAppObject"/>.
		/// </summary>
		private static WPFAppObject? _object;

		/// <summary>
		/// Gets or sets the <see cref="WPFAppObject"/>.
		/// </summary>
		public static WPFAppObject Object
		{
			get
			{
				if (_object == null)
				{
					throw new InvalidOperationException("WPF-Application has not been initialized!");
				}
				return _object;
			}
			set
			{
				_object = value;
			}
		}

		#endregion

		#region methods

		/// <summary>
		/// Gets a resource text.
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		public static string GetResourceText(string key)
		{
			return Object.RTManager.GetString(key) ?? $"!{key}!";
		}

		/// <summary>
		/// Gets a resource text.
		/// </summary>
		/// <param name="enumeration"></param>
		/// <returns></returns>
		public static string GetResourceText(Enum enumeration)
		{
			return GetResourceText($"{enumeration.GetType().FullName}.{enumeration.ToString()}");
		}

		/// <summary>
		/// Displays a given message using the <see cref="MessageWindow"/>.
		/// </summary>
		/// <param name="type">Message type</param>
		/// <param name="title">Message title</param>
		/// <param name="message">Message</param>
		public static void DisplayMessage(MessageType type, string title, string message)
		{
			var window = new MessageWindow(type, title, message);
			bool? result = window.ShowDialog();
		}

		#endregion

	}
}

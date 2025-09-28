//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp.Extensions;
using Purrleo.Core.WPFApp.Models;
using Purrleo.Extensions.Enum;
using System.IO;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Diagnostics;

namespace Purrleo.Core.WPFApp.Views
{
    /// <summary>
    /// Interaction logic for MessageWindow.xaml
    /// </summary>
    public partial class MessageWindow : Window
    {

		#region constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageWindow" /> class.
        /// </summary>
		public MessageWindow(MessageType type, string title, string message)
        {
            InitializeComponent();
            Title = title;
			var source = GetMessageIcon(type);
			Icon = source;
			MessageImage.Source = source;
			MessageTextBox.Text = message;			
		}

		#endregion

		#region resource access

		private static Dictionary<MessageType, ImageSource> MessageIcons = new Dictionary<MessageType, ImageSource>();

		/// <summary>
		/// Loads the MessageIcon from the cache or the assemlby.
		/// </summary>
		/// <param name=""></param>
		/// <returns></returns>
		private static ImageSource GetMessageIcon(MessageType type)
		{
			if (MessageIcons.ContainsKey(type))
			{
				return MessageIcons[type];
			}
			else 
			{
				var assembly = typeof(MessageWindow).Assembly;
				string iconFile = $"{assembly.GetName().Name}.Resources.media.{type.ToStringValue()}";
				using (Stream? resourceStream = assembly.GetManifestResourceStream(iconFile))
				{
					if (resourceStream == null)
					{
						throw new NotImplementedException($"The resource {iconFile} has not been implemented in the configuration of {assembly.FullName}!");
					}
					using var ms = new MemoryStream();
					resourceStream.CopyTo(ms);
					var iconSource = ImageExtensions.FromBytes(ms.ToArray());
					MessageIcons[type] = iconSource;
					return iconSource;
				}
			}
		}

		#endregion

	}
}
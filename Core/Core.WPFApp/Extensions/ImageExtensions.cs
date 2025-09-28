//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.IO;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace Purrleo.Core.WPFApp.Extensions
{
	/// <summary>
	/// Implements extensible functionality for the <see cref="Image">Image</see> type.
	/// </summary>
	public static class ImageExtensions
	{

		#region methods

		/// <summary>
		/// Create a new ImageSource from a given stream.
		/// </summary>
		/// <returns>ImageControl instance</returns>
		public static ImageSource FromStream(Stream stream)
		{
			BitmapImage source = new BitmapImage();
			source.BeginInit();
			source.StreamSource = stream;
			source.CacheOption = BitmapCacheOption.OnLoad;
			source.EndInit();
			return source;
		}

		/// <summary>
		/// Create a new ImageSource from a given file.
		/// </summary>
		/// <returns>ImageControl instance</returns>
		public static ImageSource FromBytes(byte[] bytes)
		{
			BitmapImage source = new BitmapImage();
			source.BeginInit();
			source.StreamSource = new MemoryStream(bytes);
			source.CacheOption = BitmapCacheOption.OnLoad;
			source.EndInit();
			return source;
		}

		#endregion

	}
}
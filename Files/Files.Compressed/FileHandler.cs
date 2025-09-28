//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Collections.Generic;
using System.IO.Compression;
using System.IO;
using System.Linq;

namespace Purrleo.Files.Compressed
{
	/// <summary>
	/// Implements functionality to handle the purrleo compressed file type.
	/// </summary>
	public sealed class FileHandler
	{

		#region constants

		/// <summary>
		/// File extension
		/// </summary>
		private const string Extension = ".plc";

		#endregion

		#region constructors

		/// <summary>
		/// Initializes a new instance of the FileHandler class.
		/// </summary>
		/// <param name="compressed">The actual compressed raw file content</param>
		public FileHandler(IEnumerable<byte> compressed)
		{
			Compressed = compressed;
		}

		#endregion

		/// <summary>
		/// Compressed Binary Data
		/// </summary>
		public IEnumerable<byte> Compressed { get; private set; }

		/// <summary>
		/// Decompressed Binary Data
		/// </summary>
		public IEnumerable<byte> Decompressed
		{
			get { return Decompress(Compressed); }
			set { Compressed = Compress(value); }
		}

		#region methods

		/// <summary>
		/// Compress given binary data.
		/// </summary>
		/// <param name="decompressed">Raw binary data to compress</param>
		/// <returns>Compressed Data</returns>
		public static IEnumerable<byte> Compress(IEnumerable<byte> decompressed)
		{
			byte[] decompressedBytes = decompressed.ToArray();
			using (MemoryStream decompressedFileStream = new MemoryStream(decompressedBytes))
			{
				using (MemoryStream compressedFileStream = new MemoryStream())
				{
					using (GZipStream compressionStream = new GZipStream(compressedFileStream, CompressionMode.Compress))
					{
						decompressedFileStream.CopyTo(compressionStream);
					}
					return compressedFileStream.ToArray();
				}
			}
		}

		/// <summary>
		/// Decompress given binary data.
		/// </summary>
		/// <param name="compressed">Raw compressed binary data</param>
		/// <returns>Decompressed Data</returns>
		public static IEnumerable<byte> Decompress(IEnumerable<byte> compressed)
		{
			byte[] compressedBytes = compressed.ToArray();
			using (MemoryStream compressedFileStream = new MemoryStream(compressedBytes))
			{
				using (MemoryStream decompressedFileStream = new MemoryStream())
				{
					using (GZipStream decompressionStream = new GZipStream(compressedFileStream, CompressionMode.Decompress))
					{
						decompressionStream.CopyTo(decompressedFileStream);
					}
					return decompressedFileStream.ToArray();
				}
			}
		}

		/// <summary>
		/// Create a new FileHandler instance from binary data.
		/// </summary>
		/// <param name="decompressed">The binary data to compress</param>
		/// <returns>New FileHandler instance</returns>
		public static FileHandler FromData(IEnumerable<byte> decompressed)
		{
			return new FileHandler(Compress(decompressed));
		}

		/// <summary>
		/// Load a file from a given path.
		/// </summary>
		/// <param name="directory">The directory</param>
		/// <param name="file">The name excluding the extension</param>
		/// <returns>New FileHandler instance</returns>
		public static FileHandler FromPath(string directory, string file)
		{
			return new FileHandler(File.ReadAllBytes($"{directory}\\{file}{Extension}"));
		}

		#endregion

	}
}

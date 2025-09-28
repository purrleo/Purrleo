//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Collections.Generic;
using System.IO;

namespace Purrleo.Tools.WF.DBBuilder.Models
{
	/// <summary>
	/// Implements Script handling functionality.
	/// </summary>
	public class Script
	{

		#region constants

		/// <summary>
		/// File Type of scripts.
		/// </summary>
		public const string ScriptExtension = ".sql";

		#endregion

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Script class.
		/// </summary>
		/// <param name="name">Name</param>
		/// <param name="content">Content</param>
		public Script(int sortNo, string name, string path)
		{
			SortNo = sortNo;
			Name = name;
			Path = path;
		}

		#endregion

		#region members

		/// <summary>
		/// Sorting Number
		/// </summary>
		public int SortNo { get; set; }
		
		/// <summary>
		/// Name
		/// </summary>
		public string Name { get; set; }
		
		/// <summary>
		/// Path
		/// </summary>
		public string Path { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Load a Script from a given file path.
		/// </summary>
		/// <param name="sortNo">Sorting Number</param>
		/// <param name="path">Path to given file.</param>
		/// <returns>A new Script instance</returns>
		public static Script FromFile(string path, int sortNo = 0)
		{
			return new Script(sortNo, System.IO.Path.GetFileName(path), path);
		}
		
		/// <summary>
		/// Load an array of scripts from a given directory.
		/// </summary>
		/// <param name="sortNo">Sorting Number</param>
		/// <param name="path">Path to the directory</param>
		/// <returns></returns>
		public static IEnumerable<Script> FromDirectory(string path, int sortNo = 0)
		{
			return LoadFromDirectory(path, sortNo);
		}
		
		/// <summary>
		/// Recursively load all Scripts from a given folder.
		/// </summary>
		/// <param name="path">Path to the directory</param>
		/// <param name="sortNo">Sorting number</param>
		/// <returns></returns>
		private static IEnumerable<Script> LoadFromDirectory(string path, int sortNo = 0)
		{
			List<Script> scripts = new List<Script>();
			foreach (string directoryPath in Directory.GetDirectories(path))
			{
				scripts.AddRange(LoadFromDirectory(directoryPath, sortNo));
			}
			foreach (string filePath in Directory.GetFiles(path))
			{
				if (System.IO.Path.GetExtension(filePath) == ScriptExtension)
				{
					scripts.Add(FromFile(filePath, sortNo));
				}
			}
			return scripts;
		}

		#endregion

	}
}
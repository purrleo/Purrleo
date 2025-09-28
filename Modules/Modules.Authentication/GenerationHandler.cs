//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Text;
using System;

namespace Purrleo.Modules.Authentication
{
	/// <summary>
	/// Implements string generation specific functionality.
	/// </summary>
	public sealed class GenerationHandler
	{

		#region constructor

		/// <summary>
		/// Initializes new instance of the <see cref="GenerationHandler"/> class.
		/// </summary>
		/// <param name="characters">Used Characters</param>
		/// <param name="length">Generation length</param>
		public GenerationHandler(string characters, int length)
		{
			Characters = characters;
			Length = length;
		}

		#endregion

		#region members

		/// <summary>
		/// Selection of chars to generate with.
		/// </summary>
		private string Characters { get; set; }
		/// <summary>
		/// Length to generate for.
		/// </summary>
		private int Length { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Generate a random string value.
		/// </summary>
		/// <returns>Generated string value</returns>
		public string Generate()
		{
			var builder = new StringBuilder(Length);
			var random = new Random();
			for (int i0 = 0; i0 < Length; i0++)
			{
				int index = random.Next(Characters.Length);
				builder.Append(Characters[index]);
			}
			return builder.ToString();
		}

		#endregion

	}
}

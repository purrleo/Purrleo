//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Security.Cryptography;
using System.Text;
using System;

namespace Purrleo.Modules.Authentication
{
	/// <summary>
	/// Implements Rfc2898 encryption functionality.
	/// </summary>
	public sealed class Rfc2898Handler
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="Rfc2898Handler"/> class.
		/// </summary>
		/// <param name="salt">Rfc2898 Salt</param>
		/// <param name="iterations">Rfc2898 Iteration</param>
		public Rfc2898Handler(string salt, int iterations)
		{
			Salt = salt;
			Iterations = iterations;
		}

		#endregion

		#region members

		/// <summary>
		/// Salt to use for encryption.
		/// </summary>
		private string Salt { get; }
		/// <summary>
		/// Amount of interations to encrypt for.
		/// </summary>
		private int Iterations { get; }

		#endregion

		#region methods

		/// <summary>
		/// Hashes a given string value using Rfc2898DeriveBytes.
		/// </summary>
		/// <param name="value">The string to hash</param>
		/// <returns>The hashed string.</returns>
		public string Hash(string value)
		{
			using (Rfc2898DeriveBytes pbkf2 = new Rfc2898DeriveBytes(value, Encoding.UTF8.GetBytes(Salt), Iterations, HashAlgorithmName.SHA256))
			{
				byte[] hash = pbkf2.GetBytes(32);
				return Convert.ToBase64String(hash);
			}
		}

		/// <summary>
		/// Hashes a given string value using Rfc2898DeriveBytes with a given peper.
		/// </summary>
		/// <param name="value">The string to hash</param>
		/// <returns>The hashed string.</returns>
		public string Hash(string value, string peper)
		{
			using (Rfc2898DeriveBytes pbkf2 = new Rfc2898DeriveBytes(value + peper, Encoding.UTF8.GetBytes(Salt), Iterations, HashAlgorithmName.SHA256))
			{
				byte[] hash = pbkf2.GetBytes(32);
				return Convert.ToBase64String(hash);
			}
		}

		#endregion

	}
}
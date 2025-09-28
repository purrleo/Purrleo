//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Security.Cryptography;
using System.Text;

namespace Purrleo.Modules.Authentication
{
    /// <summary>
    /// Implement MD5 encryption functionality.
    /// </summary>
	public sealed class MD5
	{

		#region methods

        /// <summary>
        /// Hashes a string using the MD5 algorythm.
        /// </summary>
        /// <param name="input">INput string</param>
        /// <returns>Hashed string</returns>
		public static string Hash(string input)
        {
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
				byte[] inputBytes = Encoding.ASCII.GetBytes(input);
				byte[] hashBytes = md5.ComputeHash(inputBytes);
				StringBuilder sb = new StringBuilder();
				for (int i = 0; i < hashBytes.Length; i++)
				{
                    sb.Append(hashBytes[i].ToString("X2"));
				}
				return sb.ToString();
			}
        }

		#endregion

	}
}
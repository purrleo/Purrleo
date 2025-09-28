//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System;

namespace Purrleo.Modules.Authentication
{
	/// <summary>
	/// Implements AES encryption and decryption functionality.
	/// </summary>
	public sealed class AESHandler
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="AESHandler"/> class.
		/// </summary>
		/// <param name="key">AES Key</param>
		/// <param name="iv">AES Iv</param>
		/// <exception cref="ArgumentException"/>
		public AESHandler(string key, string iv)
		{
			if (key.Length != 32 || iv.Length != 16)
			{
				throw new ArgumentException("The given Key or IV do not match the requirements for AES encrpytion!");
			}
			Key = key;
			IV = iv;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the Key.
		/// </summary>
		public string Key { get; }

		/// <summary>
		/// Gets the IV.
		/// </summary>
		public string IV { get; }

		#endregion

		#region methods

		/// <summary>
		/// Encrypts a string using AES.
		/// </summary>
		/// <param name="plainText">The plain text to encrypt</param>
		/// <returns>Encrypted string in base64</returns>
		public string Encrypt(string plainText)
		{
			using (Aes aesAlg = Aes.Create())
			{
				aesAlg.Key = Encoding.UTF8.GetBytes(Key);
				aesAlg.IV = Encoding.UTF8.GetBytes(IV);
				ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
				using (MemoryStream msEncrypt = new MemoryStream())
				{
					using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
					using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
					{
						swEncrypt.Write(plainText);
					}
					return Convert.ToBase64String(msEncrypt.ToArray());
				}
			}
		}

		/// <summary>
		/// Decrypts a base64 encoded AES encrypted string.
		/// </summary>
		/// <param name="cipherText">The encrypted string in base64</param>
		/// <returns>The decrypted plain text</returns>
		public string Decrypt(string cipherText)
		{
			using (Aes aesAlg = Aes.Create())
			{
				aesAlg.Key = Encoding.UTF8.GetBytes(Key);
				aesAlg.IV = Encoding.UTF8.GetBytes(IV);
				ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
				using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText)))
				using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
				using (StreamReader srDecrypt = new StreamReader(csDecrypt))
				{
					return srDecrypt.ReadToEnd();
				}
			}
		}

		#endregion

	}
}
//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Database.Models.FoundationData;
using System;

namespace Purrleo.Database.Models.Profiles
{
	/// <summary>
	/// Implements profile data handling functionality.
	/// </summary>
	public class Profile
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Profile class.
		/// </summary>
		/// <param name="email">Email</param>
		/// <param name="name1">First Name</param>
		/// <param name="name2">Last Name</param>
		/// <param name="born">Born</param>
		/// <param name="language">Language</param>
		public Profile(string email, string name1, string name2, DateTime born, Language language, ProfileType profileType)
		{
			Email = email;
			Name1 = name1;
			Name2 = name2;
			Born = born;
			Language = language;
			ProfileType = profileType;
		}

		#endregion

		#region members

		/// <summary>
		/// Get or set the Email
		/// </summary>
		public string Email { get; set; }

		/// <summary>
		/// Get or set the First Name
		/// </summary>
		public string Name1 { get; set; }

		/// <summary>
		/// Get or set the Last Name
		/// </summary>
		public string Name2 { get; set; }

		/// <summary>
		/// Get or set the Born
		/// </summary>
		public DateTime Born { get; set; }

		/// <summary>
		/// Get or set the Language
		/// </summary>
		public Language Language { get; set; }

		/// <summary>
		/// Get or set the ProfileType
		/// </summary>
		public ProfileType ProfileType { get; set; }

		#endregion

	}
}

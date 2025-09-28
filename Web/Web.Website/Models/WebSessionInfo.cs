//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Net;
using System;

namespace Purrleo.Web.Website.Models
{
	/// <summary>
	/// Implements session-info data-model functionality.
	/// </summary>
	public class WebSessionInfo
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="WebSessionInfo"/> class.
		/// </summary>
		/// <param name="guid">Guid</param>
		/// <param name="iPAddress">IPAddress</param>
		/// <param name="end">End</param>
		public WebSessionInfo(Guid guid, IPAddress? iPAddress, DateTime end)
		{
			Guid = guid;
			IPAddress = iPAddress;
			End = end;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the Guid.
		/// </summary>
		public Guid Guid { get; set; }

		/// <summary>
		/// Gets or sets the IPAddress.
		/// </summary>
		public IPAddress? IPAddress { get; set; }

		/// <summary>
		/// Gets or sets the End.
		/// </summary>
		public DateTime End { get; set; }

		#endregion

	}
}
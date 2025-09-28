//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Modules.Serialization.Json;
using Purrleo.Modules.Serialization.Json.Attributes;
using System;
using System.Net;

namespace Purrleo.Core.WebApp.Models
{
	/// <summary>
	/// Implements session data model functionality
	/// </summary>
	public class WebControllerInfo : JsonModel<WebControllerInfo>
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the SessionInfo class.
		/// </summary>
		public WebControllerInfo()
		{
			Date = DateTime.Now;
		}

		/// <summary>
		/// Initializes a new instance of the SessionInfo class.
		/// </summary>
		/// <param name="date">Date</param>
		/// <param name="ipAddress">IPAddress</param>
		/// <param name="path">Path</param>
		/// <param name="path">Port</param>
		public WebControllerInfo(DateTime date, IPAddress? ipAddress, string path, int port)
		{
			Date = date;
			IPAddress = ipAddress;
			Path = path;
			Port = port;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the Date
		/// </summary>
		[JsonProperty("DATE")]
		public DateTime Date { get; }

		/// <summary>
		/// Gets the IPAddress
		/// </summary>
		[JsonProperty("IPADDRESS")]
		public IPAddress? IPAddress { get; }

		/// <summary>
		/// Gets the Path
		/// </summary>
		[JsonProperty("PATH")]
		public string? Path { get; }

		/// <summary>
		/// Gets the Port
		/// </summary>
		[JsonProperty("PORT")]
		public int? Port { get; }

		#endregion

		#region methods

		/// <summary>
		/// Create a new SessionInfo instance from a <see cref="WebController"/>.
		/// </summary>
		/// <param name="webController">Controller</param>
		/// <returns>New SessionInfo instance</returns>
		public static WebControllerInfo FromController(WebController webController)
		{
			return new WebControllerInfo
			(
				DateTime.Now,
				webController.HttpContext.Connection.RemoteIpAddress,
				webController.HttpContext.Request.Path.ToString(),
				webController.HttpContext.Connection.RemotePort
			);
		}

		#endregion

	}
}
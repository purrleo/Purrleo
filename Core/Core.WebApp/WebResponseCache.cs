//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Collections.Generic;
using System.IO;
using System.Net;
using System;

namespace Purrleo.Core.WebApp
{
	/// <summary>
	/// Implements response cache functionality.
	/// </summary>
	public class WebResponseCache
	{

		#region constants

		/// <summary>
		/// StateResponse subdirectory.
		/// </summary>
		private const string _subDirectory = "StateResponses";

		#endregion

		#region constructors

		/// <summary>
		/// Initializes a new instance of the WebResponseCache class.
		/// </summary>
		public WebResponseCache(WebAppObject webAppObject)
		{
			StateResponseCache = new Dictionary<HttpStatusCode, byte[]>()
			{
				{ HttpStatusCode.BadRequest, File.ReadAllBytes(Path.Combine(webAppObject.ViewDirectory, _subDirectory, "BadRequest.html")) },
				{ HttpStatusCode.InternalServerError, File.ReadAllBytes(Path.Combine(webAppObject.ViewDirectory, _subDirectory, "InternalServerError.html")) },
				{ HttpStatusCode.NotFound, File.ReadAllBytes(Path.Combine(webAppObject.ViewDirectory, _subDirectory, "NotFound.html")) }
			};
			ResponseCache = new Dictionary<string, byte[]>()
			{
				{ "Test", File.ReadAllBytes(Path.Combine(webAppObject.ViewDirectory, _subDirectory, "Test.html")) },
				{ "Fallback", File.ReadAllBytes(Path.Combine(webAppObject.ViewDirectory, _subDirectory, "Fallback.html")) }
			};
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the StateResponseCache.
		/// </summary>
		private Dictionary<HttpStatusCode, byte[]> StateResponseCache { get; }

		/// <summary>
		/// Gets the ResponseCache.
		/// </summary>
		private Dictionary<string, byte[]> ResponseCache { get; }

		#endregion

		#region methods

		/// <summary>
		/// Cache a response.
		/// </summary>
		/// <param name="key">Key</param>
		/// <param name="response">Response</param>
		public void CacheResponse(string key, byte[] response)
		{
			ResponseCache.Add(key, response);
		}

		/// <summary>
		/// Get a cached response.
		/// </summary>
		/// <param name="key">Key</param>
		/// <returns>Response</returns>
		public byte[] GetCachedResponse(string key)
		{
			return ResponseCache[key];
		}

		/// <summary>
		/// Get a state response from the cache.
		/// </summary>
		/// <param name="statusCode">State</param>
		/// <returns>State Response</returns>
		/// <exception cref="NotImplementedException">Thrown if the Cache does not implement the state.</exception>
		public byte[] GetStateResponse(HttpStatusCode statusCode)
		{
			if (StateResponseCache.ContainsKey(statusCode))
			{
				return StateResponseCache[statusCode];
			}
			throw new NotImplementedException();
		}

		#endregion

	}
}
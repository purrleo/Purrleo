//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System;

namespace Purrleo.Core.Web.API
{
	/// <summary>
	/// Implements api request client pooling functionality.
	/// </summary>
	public sealed class APIPool
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="APIPool"/> class.
		/// </summary>
		/// <param name="targetDomain">Target Domain</param>
		/// <param name="clientVolume">Pool volume</param>
		/// <param name="clientTimeout">Client timeout</param>
		public APIPool(string targetDomain, int clientVolume, int clientTimeout)
		{
			for (int i0 = 0; i0 < clientVolume; i0++)
			{
				var client = new HttpClient();
				client.Timeout = TimeSpan.FromSeconds(clientTimeout);
				Pool.Add(client);
			}
		}

		#endregion

		#region members

		/// <summary>
		/// Aquire lock object.
		/// </summary>
		private object _queue = new object();

		/// <summary>
		/// Wait lock object.
		/// </summary>
		private object _waiter = new object();

		/// <summary>
		/// The pool of clients.
		/// </summary>
		private List<HttpClient> Pool = new List<HttpClient>{ };

		#endregion

		#region methods

		/// <summary>
		/// Aquire a client from the pool.
		/// </summary>
		/// <returns>Aquired http client</returns>
		public HttpClient Aquire()
		{
			lock (_queue)
			{
				while (Pool.Count < 1)
				{
					Monitor.Wait(_waiter);
				}
				HttpClient client = Pool.First();
				Pool.RemoveAt(0);
				return client;
			}
		}

		/// <summary>
		/// Release a client back to the pool.
		/// </summary>
		/// <param name="client">Released http client</param>
		public void Release(HttpClient client)
		{
			lock (_waiter)
			{
				Pool.Add(client);
				Monitor.Pulse(_waiter);
			}
		}

		#endregion

	}
}

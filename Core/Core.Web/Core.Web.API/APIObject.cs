//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API.Models;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Purrleo.Files.Message;
using Purrleo.Modules.Authentication;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Purrleo.Core.Web.API
{
	/// <summary>
	/// Implements basic API access.
	/// </summary>
	public abstract class APIObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="APIObject"/> class.
		/// </summary>
		/// <param name="config">Resource provider implementation</param>
		public APIObject(IAPIConfig config)
		{
			APIPool = new APIPool(config.TargetDomain, config.ClientVolume, config.ClientTimeout);
			Config = config;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the APIPool.
		/// </summary>
		private APIPool APIPool { get; }

		/// <summary>
		/// Gets the Config.
		/// </summary>
		private IAPIConfig Config { get; }

		#endregion

		#region interpretation methods

		/// <summary>
		/// From a json message get the state result.
		/// </summary>
		/// <param name="json">json message.</param>
		/// <returns>APIState</returns>
		public static APIState GetAPIState(JObject json)
		{
			string? state = json.GetEnum<string, APIKey>(APIKey.State);
			if (state != null)
			{
				return EnumExtensions.FromStringValue<APIState>(state);
			}
			return APIState.Error;
		}

		/// <summary>
		/// From a <see cref="FileHandler">PLM</see> get the state result from the header.
		/// </summary>
		/// <param name="fileHandler">PLM</param>
		/// <returns>APIState</returns>
		public static APIState GetAPIState(FileHandler fileHandler)
		{
			string? state = fileHandler.Header.GetEnum<string, APIKey>(APIKey.State);
            if (state != null)
            {
				return EnumExtensions.FromStringValue<APIState>(state);
			}
			return APIState.Error;
		}

		#endregion

		#region get methods

		/// <summary>
		/// Execute a Get-Request to an api endpoint.
		/// </summary>
		/// <param name="endpoint">Subpath from the url</param>
		/// <returns>API response file</returns>
		protected async Task<FileHandler> GetAsync(string endpoint)
		{
			HttpClient client = APIPool.Aquire();
			try
			{
				HttpResponseMessage response = await client.GetAsync($"{Config.TargetDomain}/{endpoint}");
				response.EnsureSuccessStatusCode();
				byte[] responseBytes = await response.Content.ReadAsByteArrayAsync();
				return new FileHandler(responseBytes);
			}
			finally
			{
				APIPool.Release(client);
			}
		}

		/// <summary>
		/// Execute a Get-Request to an api endpoint for a <see cref="APIState"/> response.
		/// </summary>
		/// <param name="endpoint">Endpoint</param>
		/// <returns>State result</returns>
		protected async Task<APIState> GetStateAsync(string endpoint)
		{
			FileHandler response = await GetAsync(endpoint);
			return GetAPIState(response.ToJson());
		}

		#endregion

		#region post methods

		/// <summary>
		/// Execute a Post-Request to an api endpoint.
		/// </summary>
		/// <param name="endpoint">Subpath from the url</param>
		/// <param name="request">Request file for the API</param>
		/// <returns>API response file</returns>
		/// <exception cref="HttpRequestException">Catch a generic network exception.</exception>
		/// <exception cref="TaskCanceledException">Catch a timeout exception.</exception>
		protected async Task<FileHandler> PostAsync(string endpoint, FileHandler request)
		{
			HttpClient client = APIPool.Aquire();
			try
			{
				using (ByteArrayContent content = new ByteArrayContent(request.Raw.ToArray()))
				{
					HttpResponseMessage response = await client.PostAsync($"{Config.TargetDomain}/{endpoint}", content);
					response.EnsureSuccessStatusCode();
					byte[] responseBytes = await response.Content.ReadAsByteArrayAsync();
					return new FileHandler(responseBytes);
				}
			}
			finally
			{
				APIPool.Release(client);
			}
		}

		/// <summary>
		/// Execute a Post-Request to an api endpoint for a <see cref="APIState"/> response.
		/// </summary>
		/// <param name="endpoint">Endpoint</param>
		/// <param name="request">Request file for the API</param>
		/// <returns>State result</returns>
		protected async Task<APIState> PostStateAsync(string endpoint, FileHandler request)
		{
			FileHandler response = await PostAsync(endpoint, request);
			JObject result = JObject.Parse(response.ToString());
			return GetAPIState(result);
		}

		#endregion

		#region put methods

		/// <summary>
		/// Execute a Put-Request to an api endpoint.
		/// </summary>
		/// <param name="endpoint">Subpath from the url</param>
		/// <param name="request">Request file for the API</param>
		/// <returns>API response file</returns>
		/// <exception cref="HttpRequestException">Catch a generic network exception.</exception>
		/// <exception cref="TaskCanceledException">Catch a timeout exception.</exception>
		protected async Task<FileHandler> PutAsync(string endpoint, FileHandler request)
		{
			HttpClient client = APIPool.Aquire();
			try
			{
				using (ByteArrayContent content = new ByteArrayContent(request.Raw.ToArray()))
				{
					HttpResponseMessage response = await client.PutAsync($"{Config.TargetDomain}/{endpoint}", content);
					response.EnsureSuccessStatusCode();
					byte[] responseBytes = await response.Content.ReadAsByteArrayAsync();
					return new FileHandler(responseBytes);
				}
			}
			finally
			{
				APIPool.Release(client);
			}
		}

		/// <summary>
		/// Execute a Put-Request to an api endpoint for a <see cref="APIState"/> response.
		/// </summary>
		/// <param name="endpoint">Endpoint</param>
		/// <param name="request">Request file for the API</param>
		/// <returns>State result</returns>
		protected async Task<APIState> PutStateAsync(string endpoint, FileHandler request)
		{
			FileHandler response = await PutAsync(endpoint, request);
			JObject result = JObject.Parse(response.ToString());
			return GetAPIState(result);
		}

		#endregion

		#region request builder methods

		/// <summary>
		/// Set the login data of a request.
		/// </summary>
		/// <param name="request">Json Request</param>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		protected void SetLogin(JObject request, string username, string password)
		{
			request.SetEnum(APIKey.Username, username);
			request.SetEnum(APIKey.Password, password);
		}

		/// <summary>
		/// Encrypt json fields.
		/// </summary>
		/// <param name="request">API Json Request</param>
		protected virtual void Encrypt(JObject request)
		{
			string? password = request.GetEnum<string, APIKey>(APIKey.Password);
			if (password != null)
			{
				request.SetEnum(APIKey.Password, MD5.Hash(password));
			}
		}

		#endregion

	}
}
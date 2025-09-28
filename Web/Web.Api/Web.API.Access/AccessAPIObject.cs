//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Newtonsoft.Json.Linq;
using Purrleo.Core.Web.API;
using Purrleo.Core.Web.API.Models;
using Purrleo.Extensions.Enum;
using Purrleo.Files.Message;
using System.Threading.Tasks;

namespace Purrleo.Web.API.Access
{
	/// <summary>
	/// Implements access service API access.
	/// </summary>
	public sealed partial class AccessAPIObject : APIObject
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the <see cref="AccessAPIObject"/> class.
		/// </summary>
		/// <param name="config"></param>
		public AccessAPIObject(IAPIConfig config) : base(config) { }

		#endregion

		#region post methods

		/// <summary>
		/// Execute a Post-Request to an api endpoint using the dedicated endpoint enumeration.
		/// </summary>
		/// <param name="path">Path</param>
		/// <param name="request">Request Json</param>
		/// <returns>Result Json</returns>
		public async Task<JObject> PostAsync(Path path, JObject request)
		{
			Encrypt(request);
			FileHandler response = await PostAsync(path.ToStringValue(), FileHandler.FromJson(request));
			return response.ToJson();
		}

		/// <summary>
		/// Execute a Post-Request to an api endpoint using the dedicated endpoint enumeration.
		/// </summary>
		/// <param name="path"></param>
		/// <param name="request"></param>
		/// <returns></returns>
		public async Task<APIState> PostStateAsync(Path path, JObject request)
		{
			Encrypt(request);
			return await PostStateAsync(path.ToStringValue(), FileHandler.FromJson(request));
		}

		#endregion

		#region put methods

		/// <summary>
		/// Execute a Put-Request to an api endpoint using the dedicated endpoint enumeration.
		/// </summary>
		/// <param name="path">Path</param>
		/// <param name="request">Request Json</param>
		/// <returns>Result Json</returns>
		public async Task<JObject> PutAsync(Path path, JObject request)
		{
			Encrypt(request);
			FileHandler response = await PutAsync(path.ToStringValue(), FileHandler.FromJson(request));
			return response.ToJson();
		}

		#endregion

		#region get methods

		/// <summary>
		/// Execute a Get-Request to an api endpoint using the dedicated endpoint enumeration.
		/// </summary>
		/// <param name="path">Path</param>
		/// <returns>Success state</returns>
		public async Task<APIState> GetStateAsync(Path path)
		{
			return await GetStateAsync(path.ToStringValue());
		}

		#endregion

	}
}
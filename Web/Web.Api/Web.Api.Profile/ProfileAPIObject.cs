//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API.Models;
using Purrleo.Core.Web.API;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Purrleo.Files.Message;
using Purrleo.Modules.Authentication;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;

namespace Purrleo.Web.API.Profile
{
	/// <summary>
	/// Implements profile service API access.
	/// </summary>
	public sealed partial class ProfileAPIObject : APIObject
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the <see cref="ProfileAPIObject"/> class.
		/// </summary>
		/// <param name="config">Resource provider implementation</param>
		public ProfileAPIObject(IAPIConfig config) : base(config) { }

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

		/// <summary>
		/// Execute a Put-Request to an api endpoint using the dedicated endpoint enumeration.
		/// </summary>
		/// <param name="path">Path</param>
		/// <param name="request">Request Json</param>
		/// <returns>Success state</returns>
		public async Task<APIState> PutStateAsync(Path path, JObject request)
		{
			Encrypt(request);
			return await PutStateAsync(path.ToStringValue(), FileHandler.FromJson(request));
		}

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
		/// <param name="path">Path</param>
		/// <param name="request">Request Json</param>
		/// <returns>Success state</returns>
		public async Task<APIState> PostStateAsync(Path path, JObject request)
		{
			Encrypt(request);
			return await PostStateAsync(path.ToStringValue(), FileHandler.FromJson(request));
		}

		#endregion

		#region encryption methods

		/// <summary>
		/// Encrypt json fields.
		/// </summary>
		/// <param name="request">API Json Request</param>
		protected override void Encrypt(JObject request)
		{
			base.Encrypt(request);
			string? proPassword = request.GetEnum<string, Key>(Key.ProPassword);
			if (proPassword != null)
			{
				request.SetEnum(Key.ProPassword, MD5.Hash(proPassword));
			}
		}

		#endregion

	}
}
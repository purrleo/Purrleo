//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Newtonsoft.Json.Linq;
using Purrleo.Core.Web.API;
using Purrleo.Core.Web.API.Models;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Purrleo.Files.Message;
using System.Threading.Tasks;

namespace Purrleo.Web.API.ProfileStorage
{
	/// <summary>
	/// Implements storage service API access.
	/// </summary>
	public sealed partial class ProfileStorageAPIObject : APIObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="ProfileStorageAPIObject"/> class.
		/// </summary>
		/// <param name="config">Resource provider implementation</param>
		public ProfileStorageAPIObject(IAPIConfig config) : base(config) { }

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
		/// <returns>Result File</returns>
		public async Task<FileHandler> PostAsync(Path path, FileHandler request)
		{
			JObject header = request.Header;
			Encrypt(header);
			request.Header = header;
			return await PostAsync(path.ToStringValue(), request);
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

	}
}
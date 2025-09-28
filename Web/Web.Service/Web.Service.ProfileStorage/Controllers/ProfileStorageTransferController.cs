//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API.Models;
using Purrleo.Core.Web.Service;
using Purrleo.Database.Models.InternalObjects;
using Purrleo.Extensions.Enum;
using Purrleo.Files.Message;
using Purrleo.Modules.Database.Extensions;
using Purrleo.Modules.Database;
using Microsoft.AspNetCore.Http;
using MySqlConnector;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Threading.Tasks;

namespace Purrleo.Web.Service.ProfileStorage.Controllers
{
	/// <summary>
	/// Implements data transfer endpoints.
	/// </summary>
	public sealed class ProfileStorageTransferController : ProfileStorageServiceController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Transfer class.
		/// </summary>
		/// <param name="profileStorageServiceObject">ProfileStorageServiceObject</param>
		/// <param name="context">HttpContext</param>
		public ProfileStorageTransferController(ProfileStorageServiceObject profileStorageServiceObject, HttpContext context) : base(profileStorageServiceObject, context) { }

		#endregion

		#region methods

		/// <summary>
		/// Create a command for the transfer of a store.
		/// </summary>
		/// <param name="procedure">Transfer program</param>
		/// <param name="connection">MySqlConnection</param>
		private async Task<MySqlCommand> CreateCommandAsync(Program procedure, MySqlConnection connection)
		{
			FileHandler request = await ServiceObject.GetMessageAsync(Request);
			JObject metaData = request.Header;
			ProfileStorageServiceObject.HashInput(metaData);
			MySqlCommand cmd = new MySqlCommand(procedure.ToStringValue(), connection)
			{
				CommandType = System.Data.CommandType.StoredProcedure
			};
			cmd.AddEnumParameter(DBHandler.ParameterType.MetaData, new MySqlParameter()
			{
				Direction = System.Data.ParameterDirection.InputOutput,
				MySqlDbType = MySqlDbType.VarChar,
				Size = 4000,
				Value = request.Header.ToString()
			});
			return cmd;
		}

		/// <summary>
		/// Download a ProfileStore from the database.
		/// </summary>
		/// <returns>PLM Header["State"] = "OK/ERROR", Content = File</returns>
		public async Task DownloadProfileStore()
		{
			MySqlConnection connection = Application.Service.AquireConnection();
			try
			{
				using (MySqlCommand cmd = await CreateCommandAsync(Program.PURR002501, connection))
				{
					cmd.AddEnumParameter(DBHandler.ParameterType.Body, new MySqlParameter()
					{
						Direction = System.Data.ParameterDirection.Output,
						MySqlDbType = MySqlDbType.LongBlob,
					});
					await cmd.ExecuteNonQueryAsync();
					FileHandler result = FileHandler.FromData(FileHandler.ContentType.RAW, cmd.GetEnumParameterValue<byte[]>(DBHandler.ParameterType.Body));
					JObject metaData = JObject.Parse((string)cmd.Parameters[DBHandler.ParameterType.MetaData.ToStringValue()].Value!);
					result[APIKey.State.ToStringValue()] = metaData[APIKey.State];
					await WritePLMResponseAsync(result);
				}
			}
			finally
			{
				Application.Service.ReleaseConnection(connection);
			}
		}

		/// <summary>
		/// Upload a ProfileStore to the database.
		/// </summary>
		/// <returns>PLM Header["State"] = "OK/ERROR", Content = Empty</returns>
		public async Task UploadProfileStore()
		{
			FileHandler request = await ServiceObject.GetMessageAsync(Request);
			MySqlConnection connection = Application.Service.AquireConnection();
			try
			{
				using (MySqlCommand cmd = await CreateCommandAsync(Program.PURR002502, connection))
				{
					cmd.AddEnumParameter(DBHandler.ParameterType.Body, new MySqlParameter()
					{
						Direction = System.Data.ParameterDirection.Input,
						MySqlDbType = MySqlDbType.LongBlob,
						Value = request.Content.ToArray()
					});
					await cmd.ExecuteNonQueryAsync();
					FileHandler result = FileHandler.FromData(FileHandler.ContentType.RAW);
					JObject metaData = JObject.Parse(cmd.GetEnumParameterValue<string>(DBHandler.ParameterType.MetaData));
					result[APIKey.State.ToStringValue()] = metaData[APIKey.State.ToStringValue()];
					await WritePLMResponseAsync(result);
				}
			}
			finally
			{
				Application.Service.ReleaseConnection(connection);
			}
		}

		#endregion

	}
}
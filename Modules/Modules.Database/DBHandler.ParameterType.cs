//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Modules.Database
{
	public sealed partial class DBHandler
	{
		/// <summary>
		/// Enumeration of commonly used api parameters.
		/// </summary>
		public enum ParameterType
		{

			/// <summary>
			/// Input Parameter
			/// </summary>
			[StringValue("pInput")]
			Input,

			/// <summary>
			/// Output Parameter
			/// </summary>
			[StringValue("pOutput")]
			Output,

			/// <summary>
			/// MetaData Parameter
			/// </summary>
			[StringValue("pMetaData")]
			MetaData,

			/// <summary>
			/// Body Parameter
			/// </summary>
			[StringValue("pBody")]
			Body

		}
	}
}

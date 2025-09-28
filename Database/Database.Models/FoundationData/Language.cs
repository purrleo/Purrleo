//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Database.Models.FoundationData
{
    /// <summary>
    /// Enumeration of availiable languages.
    /// </summary>
    public enum Language
    {

        /// <summary>
        /// English
        /// </summary>
        [StringValue("en")]
		[DBValue("ENG")]
		English = 0,

        /// <summary>
        /// German
        /// </summary>
        [StringValue("de")]
		[DBValue("GER")]
		German = 1,

        /// <summary>
        /// French
        /// </summary>
        [StringValue("fr")]
		[DBValue("FRE")]
		French = 2

    }
}
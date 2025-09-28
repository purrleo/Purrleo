//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App;
using Purrleo.Database.Models.FoundationData;
using System;

namespace Purrleo.Core.WPFApp
{
    /// <summary>
    /// Implements WPF aaplication configuration functionality.
    /// </summary>
    public abstract class WPFAppConfig : AppConfig
    {

        #region constructors

        /// <summary>
        /// Initializes a new instance of the WPFAppConfig class.
        /// </summary>
        /// <param name="type">Application type</param>
        public WPFAppConfig(Type type) : base(type) { }

        #endregion

        #region members

        /// <summary>
        /// Gets the Language
        /// </summary>
        public abstract Language Language { get; }

		#endregion

	}
}

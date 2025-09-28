//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Core.App.Hostable
{
    /// <summary>
    /// Implements hostable app configuration functionality.
    /// </summary>
    public abstract class HostableAppConfig : AppConfig
    {

        #region constructors

        /// <summary>
        /// Initializes a new instance of the HostableAppConfig class.
        /// </summary>
        /// <param name="type">Application type</param>
        public HostableAppConfig(Type type) : base(type) { }

        #endregion

    }
}
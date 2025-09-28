//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App;
using System;

namespace Purrleo.Tools.WF.DBBuilder
{
    /// <summary>
    /// Implements resource provider functionality.
    /// </summary>
    public sealed class DBBuilderConfig : AppConfig
    {

        #region constructors

        /// <summary>
        /// Initializes a new instance of the BuilderConfig class.
        /// </summary>
        public DBBuilderConfig() : base(typeof(DBBuilderObject)) { }

        #endregion

    }
}
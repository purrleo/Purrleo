//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App;
using System;

namespace Purrleo.Tools.WF.FileExplorer
{
    /// <summary>
    /// Implements resource provider functionality.
    /// </summary>
    public sealed class FileExplorerConfig : AppConfig
    {

        #region constructors

        /// <summary>
        /// Initializes a new instance of the FileExplorerConfig class.
        /// </summary>
        public FileExplorerConfig() : base(typeof(FileExplorerObject)) { }

        #endregion

    }
}
//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Hostable;
using System;

namespace Purrleo.Core.WebApp
{
    /// <summary>
    /// Implements web application specific functionality.
    /// </summary>
    public abstract class WebAppConfig : HostableAppConfig
    {

        #region contructors

        /// <summary>
        /// Initializes a new instance of the WebAppConfig class.
        /// </summary>
        /// <param name="type">Application type</param>
        public WebAppConfig(Type type) : base(type) { }

        #endregion

        #region members

        /// <summary>
        /// Is the web application hosted via a reverse proxy?
        /// </summary>
        public abstract bool ReverseProxy { get; }
		
        /// <summary>
        /// Configurable path to the view directory.
        /// </summary>
        public abstract string ViewDirectory { get; }

        #endregion

    }
}
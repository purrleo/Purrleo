//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp;
using Purrleo.Modules.Database;
using System.Collections.Generic;
using System;

namespace Purrleo.Core.Web.Service.Config
{
    /// <summary>
    /// ResourceProvider interface for implementing projects.
    /// </summary>
    public abstract class ServiceConfig : WebAppConfig, IDBConfig
	{

        #region constructors

        /// <summary>
        /// Initializes a new instance of the ServiceConfig class.
        /// </summary>
        /// <param name="type">Application type</param>
        public ServiceConfig(Type type) : base(type) { }

		#endregion

		#region Service

		public abstract string ServiceAddress { get; }
		public abstract IEnumerable<int> ServicePorts { get; }

		#endregion

		#region Database

		public abstract string DBAddress { get; }
		public abstract string DBUsername { get; }
		public abstract string DBPassword { get; }
		public abstract string DBSchema { get; }
		public abstract int DBPort { get; }
		public abstract int DBVolume { get; }

		#endregion

		#region Encryption

		public abstract int Rfc2898Iterations { get; }
		public abstract string Rfc2898Salt { get; }

		#endregion

	}
}
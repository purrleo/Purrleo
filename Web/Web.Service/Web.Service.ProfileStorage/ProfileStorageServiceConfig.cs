//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.Service.Config;
using System.Collections.Generic;
using System.Linq;

namespace Purrleo.Web.Service.ProfileStorage
{
    /// <summary>
    /// Implements ResourceProvider functionality.
    /// </summary>
    public sealed class ProfileStorageServiceConfig : ServiceConfig
    {

        #region constructors

        /// <summary>
        /// Initializes a new instance of the ProfileStorageServiceConfig class.
        /// </summary>
        public ProfileStorageServiceConfig() : base(typeof(ProfileStorageServiceObject)) { }

		#endregion

		#region basic settings

		public override string ServiceAddress => GetSettingsValue("Settings/Address");
		public override IEnumerable<int> ServicePorts => GetSettingsValue("Settings/Ports").Split(';').Select(port => int.Parse(port));
		public override bool ReverseProxy => bool.Parse(GetSettingsValue("Settings/ReverseProxy"));
		public override string ViewDirectory => GetSettingsValue("Settings/ViewDirectory");

		#endregion

		#region database

		public override string DBAddress => GetSettingsValue("Settings/Database/Address");
		public override string DBUsername => GetSettingsValue("Settings/Database/Username");
		public override string DBPassword => GetSettingsValue("Settings/Database/Password");
		public override string DBSchema => GetSettingsValue("Settings/Database/Schema");
		public override int DBPort => int.Parse(GetSettingsValue("Settings/Database/Port"));
		public override int DBVolume => int.Parse(GetSettingsValue("Settings/Database/Volume"));

		#endregion

		#region encryption

		public override int Rfc2898Iterations => int.Parse(GetSettingsValue("Settings/Encryption/Rfc2898/Iterations"));
		public override string Rfc2898Salt => GetSettingsValue("Settings/Encryption/Rfc2898/Salt");

		#endregion

	}
}
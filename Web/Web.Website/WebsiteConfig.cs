//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Config;
using Purrleo.Core.Web.API;
using Purrleo.Core.WebApp;

namespace Purrleo.Web.Website
{
    /// <summary>
    /// ResourceProvider implementation.
    /// </summary>
    public sealed class WebsiteConfig : WebAppConfig
    {

        #region constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="WebsiteObject"/> class.
        /// </summary>
        public WebsiteConfig() : base(typeof(WebsiteObject)) { }

		#endregion

		#region Address & Ports

		public string Address => GetSettingsValue("Settings/Address");
		public int HttpsPort => int.Parse(GetSettingsValue("Settings/HttpsPort"));
		public int HttpPort => int.Parse(GetSettingsValue("Settings/HttpPort"));

		#endregion

		#region Reverse Proxies

		public override bool ReverseProxy => bool.Parse(GetSettingsValue("Settings/ReverseProxy"));

		#endregion

		#region Dynamic file directories

		public override string ViewDirectory => GetSettingsValue("Settings/ViewDirectory");
		public string ResourceDirectory => GetSettingsValue("Settings/ResourceDirectory");

		#endregion

		#region Certificate

		public bool UseCertificate => bool.Parse(GetSettingsValue("Settings/Certificate/Use"));
		public string CertificatePath => GetSettingsValue("Settings/Certificate/Path");
		public string CertificatePassword => GetSettingsValue("Settings/Certificate/Password");

		#endregion

		#region Cookies

		public string CookieDomain => GetSettingsValue("Settings/Cookies/Domain");
		public bool SecureCookie => bool.Parse(GetSettingsValue("Settings/Cookies/Secure"));

		#endregion

		#region AES Encryption

		public string AESKey => GetSettingsValue("Settings/Encryption/AES/Key");
		public string AESIV => GetSettingsValue("Settings/Encryption/AES/IV");

		#endregion

		#region API Configs

		public APIConfig AccessAPIConfig => new APIConfig(this, "AccessAPIConfig");
		public APIConfig ProfileAPIConfig => new APIConfig(this, "ProfileAPIConfig");
		public APIConfig ProfileStorageAPIConfig => new APIConfig(this, "ProfileStorageAPIConfig");
		public class APIConfig : ConfigObject, IAPIConfig
		{
			private string _apiName;
			public APIConfig(WebsiteConfig websiteConfig, string apiName) : base(websiteConfig) => _apiName = apiName;
			public string TargetDomain => AppConfig.GetSettingsValue($"Settings/API/{_apiName}/TargetDomain");
			public int ClientVolume => int.Parse(AppConfig.GetSettingsValue($"Settings/API/{_apiName}/ClientVolume"));
			public int ClientTimeout => int.Parse(AppConfig.GetSettingsValue($"Settings/API/{_apiName}/ClientTimeout"));
		}

		#endregion

	}
}
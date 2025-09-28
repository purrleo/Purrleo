//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API;
using Purrleo.Core.WebApp;
using Purrleo.Modules.Authentication;
using Purrleo.Web.API.Access;
using Purrleo.Web.API.Profile;
using Purrleo.Web.API.ProfileStorage;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System;

namespace Purrleo.Web.Website
{
    /// <summary>
    /// Implements Website application handling functionality.
    /// </summary>
    public sealed partial class WebsiteObject : WebAppObject
	{

		#region contructors

		/// <summary>
		/// Initializes a new instance of the <see cref="WebsiteObject"/> class.
		/// </summary>
		/// <param name="config">Website configuration</param>
		public WebsiteObject(WebsiteConfig config) : base (config)
		{
			AESHandler = new AESHandler(config.AESKey, config.AESIV);
			APIObjects = new Dictionary<Type, APIObject>()
			{
				{ typeof(AccessAPIObject), new AccessAPIObject(config.AccessAPIConfig) },
				{ typeof(ProfileAPIObject), new ProfileAPIObject(config.ProfileAPIConfig) },
				{ typeof(ProfileStorageAPIObject), new ProfileStorageAPIObject(config.ProfileStorageAPIConfig) }
			};
			CookieDomain = config.CookieDomain;
			Domain = config.Address;
			SecureCookie = config.SecureCookie;
			WebsiteConfig = config;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the AESHandler.
		/// </summary>
		public AESHandler AESHandler { get; }

		/// <summary>
		/// Gets the APIObjects.
		/// </summary>
		private Dictionary<Type, APIObject> APIObjects { get; }

		/// <summary>
		/// Gets the Domain.
		/// </summary>
		public override string Domain { get; }

		/// <summary>
		/// Gets the CookieDomain.
		/// </summary>
		public string CookieDomain { get; }

		/// <summary>
		/// Gets the ResourceDirectory path.
		/// </summary>
		public string ResourceDirectory
		{
			get
			{
				return WebsiteConfig.ResourceDirectory;
			}
		}

		/// <summary>
		/// Gets the SecureCookie state.
		/// </summary>
		public bool SecureCookie { get; }

		/// <summary>
		/// Gets the WebsiteConfig.
		/// </summary>
		private WebsiteConfig WebsiteConfig { get; }

		#endregion

		#region hosting methods

		/// <summary>
		/// Build the application.
		/// </summary>
		/// <param name="builder">WebApplicationBuilder</param>
		protected override WebApplication Build(WebApplicationBuilder builder, bool reverseProxy = true)
		{
			if (!reverseProxy)
			{
				builder.WebHost.ConfigureKestrel((context, serverOptions) =>
				{
					if (WebsiteConfig.UseCertificate)
					{
						X509Certificate2 certificate = new X509Certificate2(WebsiteConfig.CertificatePath, WebsiteConfig.CertificatePassword);
						serverOptions.ListenAnyIP(WebsiteConfig.HttpsPort, listenOptions =>
						{
							listenOptions.UseHttps(certificate);
						});
					}
					else
					{
						serverOptions.ListenAnyIP(WebsiteConfig.HttpsPort);
					}
					serverOptions.ListenAnyIP(WebsiteConfig.HttpPort);
				});
			}
			else
			{

			}
			builder.Services.AddControllersWithViews();
			WebApplication app = builder.Build();
			app.UseCors(x => x
				.AllowAnyMethod()
				.AllowAnyHeader()
				.SetIsOriginAllowed(origin => true)
				.AllowCredentials()
			);
			return app;
		}

		/// <summary>
		/// Internal logic for <see cref="WebAppObject.Initialize"/>
		/// </summary>
		protected override void InitializeInternal()
		{
			Application.WebsiteObject = this;
		}

		#endregion

		#region website methods

		/// <summary>
		/// Checks if a session is valid.
		/// </summary>
		/// <param name="sessionGuid">Session Guid</param>
		/// <returns>Validity state</returns>
		public bool CheckSession(Guid sessionGuid)
		{
			return false;
		}

		/// <summary>
		/// Get an initialized <see cref="APIObject"/> from the <see cref="APIObjects"/> collection.
		/// </summary>
		/// <typeparam name="T">Type of API to retrieve.</typeparam>
		/// <returns>APIObject</returns>
		public T GetAPI<T>() where T : APIObject
		{
			return (T)APIObjects[typeof(T)];
		}

		#endregion

	}
}
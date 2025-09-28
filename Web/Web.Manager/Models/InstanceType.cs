//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;
using Purrleo.Web.Manager.Attributes;

namespace Purrleo.Web.Manager.Models
{
	/// <summary>
	/// Defines a selection of instance types.
	/// </summary>
	public enum InstanceType
	{

		/// <summary>
		/// AccessService
		/// </summary>
		[StringValue("AccessService")]
		[Instance(typeof(Service.Access.AccessServiceObject), typeof(Service.Access.AccessServiceConfig))]
		AccessService,

		/// <summary>
		/// ProfileService
		/// </summary>
		[StringValue("ProfileService")]
		[Instance(typeof(Service.Profile.ProfileServiceObject), typeof(Service.Profile.ProfileServiceConfig))]
		ProfileService,

		/// <summary>
		/// ProfileStorageService
		/// </summary>
		[StringValue("ProfileStorageService")]
		[Instance(typeof(Service.ProfileStorage.ProfileStorageServiceObject), typeof(Service.ProfileStorage.ProfileStorageServiceConfig))]
		ProfileStorageService,

		/// <summary>
		/// Website
		/// </summary>
		[StringValue("Website")]
		[Instance(typeof(Website.WebsiteObject), typeof(Website.WebsiteConfig))]
		Website

	}
}

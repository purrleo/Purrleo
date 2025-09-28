//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.Service;
using Purrleo.Web.Manager.Attributes;
using Purrleo.Web.Manager.Models;
using System.Linq;
using System.Reflection;
using System;

namespace Purrleo.Web.Manager
{
	/// <summary>
	/// Implements generic service creation functionality.
	/// </summary>
	public class ServiceFactory
	{

		#region methods
/*
		/// <summary>
		/// Create a service instance based on its registered <see cref="ServiceType">type enumeration</see>.
		/// </summary>
		/// <param name="serviceType">Type enumeration</param>
		/// <returns>Initialized service instance as generic <see cref="ServiceObject">ServiceObject</see>.</returns>
		/// <exception cref="Exception">In case the service is not registered an exception will be thrown.</exception>
		public static ServiceObject CreateService(ServiceType serviceType)
		{
			FieldInfo? fieldInfo = serviceType.GetType().GetField(serviceType.ToString());
			ServiceConfigAttribute? attribute = (ServiceConfigAttribute?)fieldInfo?.GetCustomAttributes(typeof(ServiceConfigAttribute), false).FirstOrDefault();
			if (attribute == null)
			{
				throw new Exception($"Service type {serviceType} not configured!");
			}
			object serviceConfig = Activator.CreateInstance(attribute.ConfigType)!;
			ServiceObject serviceObject = (ServiceObject)Activator.CreateInstance(attribute.ServiceType, serviceConfig)!;
			serviceObject.Initialize();
			return serviceObject;
		}
*/

		#endregion

	}
}

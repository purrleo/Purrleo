//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Hostable;
using System;

namespace Purrleo.Web.Manager.Attributes
{
	/// <summary>
	/// Defines types for an instance.
	/// </summary>
	[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
	public class InstanceAttribute : Attribute
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Instance class.
		/// </summary>
		/// <param name="objectType">Type of the hosted object</param>
		/// <param name="configType">Type of the hosted object's configuration</param>
		public InstanceAttribute(Type objectType, Type configType)
		{
			if (!objectType.IsSubclassOf(typeof(HostableAppObject)))
			{
				throw new InvalidOperationException($"Type {objectType.FullName} is not subclass of {typeof(HostableAppObject).FullName}!");
			}
			if (!configType.IsSubclassOf(typeof(HostableAppConfig)))
			{
				throw new InvalidOperationException($"Type {configType.FullName} is not subclass of {typeof(HostableAppConfig).FullName}!");
			}
			ObjectType = objectType;
			ConfigType = configType;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the InstanceType.
		/// </summary>
		public Type ObjectType { get; }

		/// <summary>
		/// Gets the ConfigType
		/// </summary>
		public Type ConfigType { get; }

		#endregion

	}
}
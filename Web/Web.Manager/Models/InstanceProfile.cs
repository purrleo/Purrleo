//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Collections.Generic;
using System;

namespace Purrleo.Web.Manager.Models
{
	/// <summary>
	/// Datamodel for an instance profile
	/// </summary>
	public class InstanceProfile
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="InstanceProfile"/> class.
		/// </summary>
		public InstanceProfile() { }

		/// <summary>
		/// Initializes a new instance of the <see cref="InstanceProfile"/> class.
		/// </summary>
		/// <param name="name"></param>
		/// <param name="lmDate"></param>
		/// <param name="desc"></param>
		/// <param name="instanceTypes"></param>
		public InstanceProfile(string name, DateTime lmDate, string? desc, List<InstanceType> instanceTypes)
		{
			Name = name;
			LmDate = lmDate;
			Desc = desc;
			InstanceTypes = instanceTypes;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the Name.
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the LastModification.
		/// </summary>
		public DateTime LmDate { get; set; }

		/// <summary>
		/// Gets or sets the Description.
		/// </summary>
		public string? Desc { get; set; }

		/// <summary>
		/// Gets or sets the InstanceTypes.
		/// </summary>
		public List<InstanceType> InstanceTypes { get; set; }

		#endregion

	}
}

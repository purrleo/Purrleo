//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Collections.Generic;
using System.Linq;

namespace Purrleo.Tools.WF.DBBuilder.Models
{
	/// <summary>
	/// Implements script collection management functionality.
	/// </summary>
	public class ScriptCollection
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the ScriptCollection class.
		/// </summary>
		public ScriptCollection()
		{
			Scripts = new List<Script>();
		}

		#endregion

		#region members

		/// <summary>
		/// Contained Script models.
		/// </summary>
		public IEnumerable<Script> Scripts
		{
			get; set;
		}

		#endregion

		#region methods

		/// <summary>
		/// Add a single script model to the collection.
		/// </summary>
		/// <param name="script">Script model</param>
		public void Add(Script script)
		{
			List<Script> scripts = Scripts.ToList();
			scripts.Add(script);
			Scripts = scripts.OrderBy(x => x.SortNo).ThenBy(x => x.Name).ToList();
		}
		
		/// <summary>
		/// Add a range of script models to the collection.
		/// </summary>
		/// <param name="addedScripts">Script models</param>
		public void Add(IEnumerable<Script> addedScripts)
		{
			List<Script> scripts = Scripts.ToList();
			scripts.AddRange(addedScripts);
			Scripts = scripts.OrderBy(x => x.SortNo).ThenBy(x => x.Name).ToList();
		}
		
		/// <summary>
		/// Clear the collection.
		/// </summary>
		public void Clear()
		{
			Scripts = new List<Script>();
		}
		
		/// <summary>
		/// Remove a script model from the list.
		/// </summary>
		/// <param name="index">Index to remove at.</param>
		public void Remove(int index)
		{
			List<Script> scripts = Scripts.ToList();
			scripts.RemoveAt(index);
			Scripts = scripts.OrderBy(x => x.SortNo).ThenBy(x => x.Name).ToList();
		}
		
		/// <summary>
		/// Remove a given script instance from the list.
		/// </summary>
		/// <param name="script">Script model instance</param>
		public void Remove(Script script)
		{
			List<Script> scripts = Scripts.ToList();
			scripts.Remove(script);
			Scripts = scripts.OrderBy(x => x.SortNo).ThenBy(x => x.Name).ToList();
		}
		
		/// <summary>
		/// Reorder the list.
		/// </summary>
		public void Reorder()
		{
			Scripts = Scripts.OrderBy(x => x.SortNo).ThenBy(x => x.Name).ToList();
		}

		#endregion

	}
}
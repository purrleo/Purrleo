//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
namespace Purrleo.Core.Web.API
{
	/// <summary>
	/// ResourceProvider interface for implementing projects.
	/// </summary>
	public interface IAPIConfig
	{

		#region members

		/// <summary>
		/// Gets the Domain.
		/// </summary>
		string TargetDomain { get; }

		/// <summary>
		/// Gets the ClientVolume.
		/// </summary>
		int ClientVolume { get; }

		/// <summary>
		/// Gets the ClientTimeout.
		/// </summary>
		int ClientTimeout { get; }

		#endregion

	}
}
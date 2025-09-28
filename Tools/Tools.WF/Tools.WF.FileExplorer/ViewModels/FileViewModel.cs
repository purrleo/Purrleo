//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.ComponentModel;

namespace Purrleo.Tools.WF.FileExplorer.ViewModels
{
	/// <summary>
	/// Implements file viewmodel functionality.
	/// </summary>
	public abstract class FileViewModel : INotifyPropertyChanged
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the FileViewModel class.
		/// </summary>
		/// <param name="changed">Changed</param>
		public FileViewModel(bool changed)
		{
			Changed = changed;
		}

		#endregion

		#region members

		/// <summary>
		/// PropertyChangedEventHandler
		/// </summary>
		public event PropertyChangedEventHandler? PropertyChanged;

		/// <summary>
		/// Gets the Name.
		/// </summary>
		public string Name
		{
			get
			{
				if (Path != null)
				{
					return System.IO.Path.GetFileName(Path);
				}
				return "New File";
			}
		}

		/// <summary>
		/// Gets or sets the Path.
		/// </summary>
		public string? Path { get; set; }

		/// <summary>
		/// Gets the 
		/// </summary>
		public bool Changed { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Invokes PropertyChanged event.
		/// </summary>
		/// <param name="propertyName">PropertyName</param>
		public void OnPropertyChanged(string propertyName)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		/// <summary>
		/// Invokes PropertyChanged event on all properties.
		/// </summary>
		public void OnPropertyChangedForAll()
		{
			foreach (var property in GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
			{
				if (property.CanRead)
				{
					OnPropertyChanged(property.Name);
				}
			}
		}

		#endregion

	}
}
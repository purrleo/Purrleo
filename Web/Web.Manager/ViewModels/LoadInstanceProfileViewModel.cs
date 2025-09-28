//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp.Input;
using Purrleo.Core.WPFApp.ViewModels;
using Purrleo.Extensions.DateTime;
using Purrleo.Web.Manager.Models;
using Purrleo.Web.Manager.Repositories;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System;

namespace Purrleo.Web.Manager.ViewModels
{
	public class LoadInstanceProfileViewModel : ViewModelBase
	{

		#region constructors

		/// <summary>
		/// Initializes an new instance of the <see cref="LoadInstanceProfileViewModel"/> class.
		/// </summary>
		public LoadInstanceProfileViewModel()
		{
			Selection = new ObservableCollection<InstanceProfileViewModel>();
			foreach (InstanceProfile profile in InstanceProfileRepository.ReadXmlFile().ToList())
			{
				Selection.Add(new InstanceProfileViewModel(profile, delegate { SelectValue(profile); }));
			}
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the Selected state.
		/// </summary>
		public bool ValueSelected
		{
			get
			{
				return SelectedValue != null;
			}
		}

		/// <summary>
		/// Gets or sets the selected Profile.
		/// </summary>
		public InstanceProfile? SelectedValue { get; private set; }

		/// <summary>
		/// Gets the selection of instance profiles.
		/// </summary>
		public ObservableCollection<InstanceProfileViewModel> Selection { get; }

		#endregion

		#region methods

		/// <summary>
		/// Select a given profile.
		/// </summary>
		private void SelectValue(InstanceProfile profile)
		{
			SelectedValue = profile;
			foreach (var vm in Selection)
			{
				vm.IsSelected = vm.Profile == profile;
			}
			OnPropertyChanged(nameof(ValueSelected));
		}

		#endregion

		#region classes

		/// <summary>
		/// Declares a viewmodel as context for one option of the selection.
		/// </summary>
		public class InstanceProfileViewModel : ViewModelBase
		{
			private bool _isSelected;
			public InstanceProfileViewModel(InstanceProfile profile, Action<object?> selectExecute)
			{
				Profile = profile;
				SelectCommand = new Command(selectExecute);
			}
			public string? Desc => Profile.Desc;
			public bool IsSelected
			{
				get
				{
					return _isSelected;
				}
				set
				{
					if (_isSelected != value)
					{
						_isSelected = value;
						OnPropertyChanged(nameof(IsSelected));
					}
				}
			}
			public string LmDateString => Profile.LmDate.ToDisplayString();
			public string Name => Profile.Name;
			public InstanceProfile Profile { get; }
			public ICommand SelectCommand { get; }
		}

		#endregion

	}
}

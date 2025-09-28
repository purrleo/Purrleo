//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp.Input;
using Purrleo.Core.WPFApp.ViewModels;
using Purrleo.Core.WPFApp;
using Purrleo.Web.Manager.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System;

namespace Purrleo.Web.Manager.ViewModels
{
	/// <summary>
	/// Implements view-model functionality for the AddInstanceView
	/// </summary>
	public class AddInstanceViewModel : ViewModelBase
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="AddInstanceViewModel"/> class.
		/// </summary>
		/// <param name="mainWindowViewModel"></param>
		public AddInstanceViewModel(MainWindowViewModel mainWindowViewModel)
		{
			Selection = new ObservableCollection<InstanceTypeViewModel>();
			foreach (InstanceType type in Enum.GetValues(typeof(InstanceType)))
			{
				bool isOption = true;
				foreach (InstanceViewModel instanceViewModel in mainWindowViewModel.InstanceViewModels)
				{
					if (instanceViewModel.Instance.Type == type)
					{
						isOption = false;
						break;
					}
				}
				if (isOption)
				{
					Selection.Add(new InstanceTypeViewModel(type, delegate { SelectValue(type); }));
				}
			}
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the selected state.
		/// </summary>
		public bool ValueSelected
		{
			get
			{
				return SelectedValue != null;
			}
		}

		/// <summary>
		/// Gets or sets the selected value.
		/// </summary>
		public InstanceType? SelectedValue { get; private set; }

		/// <summary>
		/// Gets the selection.
		/// </summary>
		public ObservableCollection<InstanceTypeViewModel> Selection { get; }

		#endregion

		#region methods

		/// <summary>
		/// Selectes a value.
		/// </summary>
		/// <param name="type"></param>
		private void SelectValue(InstanceType type)
		{
			SelectedValue = type;
			foreach (var vm in Selection)
			{
				vm.IsSelected = vm.Type == type;
			}
			OnPropertyChanged(nameof(ValueSelected));
		}

		#endregion

		#region classes

		/// <summary>
		/// Declares a viewmodel as context for one option of the selection.
		/// </summary>
		public class InstanceTypeViewModel : ViewModelBase
		{
			private bool _isSelected;
			public InstanceTypeViewModel(InstanceType type, Action<object?> selectExecute)
			{
				Type = type;
				SelectCommand = new Command(selectExecute);
			}
			public InstanceType Type { get; }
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
			public string Name => WPFApp.GetResourceText(Type);
			public ICommand SelectCommand { get; }
		}

		#endregion

	}
}
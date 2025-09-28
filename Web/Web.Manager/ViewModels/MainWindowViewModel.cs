//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp.ViewModels;
using Purrleo.Web.Manager.Models;
using System.Collections.Generic;
using System;

namespace Purrleo.Web.Manager.ViewModels
{
    /// <summary>
    /// Implements view-model functionality for the MainWindow.
    /// </summary>
    public class MainWindowViewModel : ViewModelBase
    {

        #region constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
        /// </summary>
        public MainWindowViewModel()
        {
            InstanceViewModels = new List<InstanceViewModel>();
        }

        #endregion

        #region members

        /// <summary>
        /// Managed instance view models.
        /// </summary>
        public List<InstanceViewModel> InstanceViewModels { get; set; }

        #endregion

        #region methods

        /// <summary>
        /// Add an instance to the collection.
        /// </summary>
        /// <param name="type"></param>
        public InstanceViewModel AddInstance(InstanceType type)
        {
            if (GetInstance(type) != null)
            {
                throw new InvalidOperationException($"Instance of type {type.ToString()} is already in collection!");
            }
            var vm = new InstanceViewModel(type);
			InstanceViewModels.Add(vm);
            return vm;
        }

        /// <summary>
        /// Remove an instance from the collection.
        /// </summary>
        /// <param name="type"></param>
        public void RemoveInstance(InstanceViewModel vm)
        {
            if (!InstanceViewModels.Contains(vm))
            {
				throw new InvalidOperationException($"Can not remove Instance because it has not been added to the collection!");
			}
            if (vm.Active)
            {
                throw new InvalidOperationException($"Can not remove Instance because it is active!");
            }
            InstanceViewModels.Remove(vm);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public InstanceViewModel? GetInstance(InstanceType type)
        {
            foreach (InstanceViewModel instanceViewModel in InstanceViewModels)
            {
                if (instanceViewModel.Instance.Type == type)
                {
                    return instanceViewModel;
                }
            }
            return null;
        }

        public void SetProfile(InstanceProfile profile)
        {

        }

        public InstanceProfile GetProfile()
        {
            return new InstanceProfile();
        }

        #endregion

    }
}
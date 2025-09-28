//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.ComponentModel;

namespace Purrleo.Core.WPFApp.ViewModels
{
    /// <summary>
    /// Implements basic functionality for implementing viewmodel classes.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {

        #region private members

        /// <summary>
        /// Binding eventhandler.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        #endregion

        #region property changed methods

        /// <summary>
        /// Call to refresh view control on property change.
        /// </summary>
        /// <param name="propertyName"></param>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Call to refresh all view controls.
        /// </summary>
        protected void OnPropertyChangedForAll()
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

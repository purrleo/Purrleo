//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Models;
using Purrleo.Applications.Diary.ViewModels.Entities.Day;

namespace Purrleo.Applications.Diary.ViewModels.Layout
{
	/// <summary>
	/// ViewModel class for managing all templates.
	/// </summary>
	public class TemplatesViewModel
	{
		#region constructors

		/// <summary>
		/// Initialize a new instance of the TemplatesViewModel class.
		/// </summary>
		public TemplatesViewModel()
		{
			_dayTemplateViewModels = DayTemplate.All().Select(dt => new DayTemplateViewModel(dt, WriteMode.Update)).ToList();
		}

		#endregion

		#region members

		/// <summary>
		/// All templates loaded into their respective viewmodels.
		/// </summary>
		private List<DayTemplateViewModel> _dayTemplateViewModels;
		
		/// <summary>
		/// Expose all templates to be displayed with pending changes applied.
		/// </summary>
		public List<DayTemplateViewModel> DayTemplateViewModels => _dayTemplateViewModels.Where(vm => vm.WriteMode == WriteMode.Update || vm.WriteMode == WriteMode.Insert).ToList();

		#endregion

		#region methods

		/// <summary>
		/// Insert a new template.
		/// </summary>
		public void InsertTemplate()
		{
			_dayTemplateViewModels.Add(new DayTemplateViewModel(DayTemplate.FromContext(_dayTemplateViewModels.Select(vm => vm.DayTemplate).ToList()), WriteMode.Insert));
			Save();
			Load();
		}
		/// <summary>
		/// Load all templates.
		/// </summary>
		public void Load()
		{
			_dayTemplateViewModels = DayTemplate.All().Select(dt => new DayTemplateViewModel(dt, WriteMode.Update)).ToList();
		}
		/// <summary>
		/// Save all pending changes.
		/// </summary>
		public void Save()
		{
			foreach (var dayTemplateViewModel in _dayTemplateViewModels)
			{
				dayTemplateViewModel.Save();
			}
		}

		#endregion

	}
}
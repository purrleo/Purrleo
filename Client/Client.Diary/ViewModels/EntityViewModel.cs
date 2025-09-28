using Purrleo.Applications.Diary.Interfaces;
using System.ComponentModel;

namespace Purrleo.Applications.Diary.ViewModels
{
	public enum WriteMode { Insert, Update, Delete, None }
	public abstract class EntityViewModel : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler? PropertyChanged;
		public abstract IEntityModel EntityModel { get; }
		public abstract WriteMode WriteMode { get; set; }
		public bool Changed { get; protected set; }
		public string LastModified => $"Last Modified {LmDate.ToString("dd.MM.yyyy HH:mm:ss")}";
		public abstract DateTime LmDate { get; }
		public void Delete()
		{
			switch (WriteMode)
			{
				case WriteMode.Insert: WriteMode = WriteMode.None; break;
				case WriteMode.Update: WriteMode = WriteMode.Delete; break;
			}
		}
		protected void OnPropertyChanged(string PropertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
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
	}
}
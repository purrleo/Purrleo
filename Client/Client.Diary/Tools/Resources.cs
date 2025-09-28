using Microsoft.Maui.Controls;
using System.Diagnostics;

namespace Purrleo.Applications.Diary.Tools
{
	public static class Resources
	{
		public static object? GetMergedResourceValue(string key)
		{
            if (Application.Current != null)
            {
				foreach (var dictionary in Application.Current.Resources.MergedDictionaries)
				{
					if (dictionary.TryGetValue(key, out object value))
					{
						return value;
					}
				}
			}
			return null;
		}
	}
}
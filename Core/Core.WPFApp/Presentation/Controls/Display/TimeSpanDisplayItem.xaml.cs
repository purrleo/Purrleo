//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.TimeSpan;
using System.Windows;
using System.Windows.Controls;
using System;

namespace Purrleo.Core.WPFApp.Presentation.Controls.Display
{
	/// <summary>
	/// Implements logic for the TimeSpanDisplayItem
	/// </summary>
	public partial class TimeSpanDisplayItem : UserControl
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the TimeSpanDisplayItem class.
		/// </summary>
		public TimeSpanDisplayItem()
		{
			InitializeComponent();
		}

		#endregion

		#region members

		/// <summary>
		/// Caption DependencyProperty
		/// </summary>
		public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(nameof(Caption), typeof(string), typeof(TimeSpanDisplayItem), new PropertyMetadata(default(string), OnCaptionChanged));

		/// <summary>
		/// DateTimeFormat DependencyProperty
		/// </summary>
		public static readonly DependencyProperty TimeSpanFormatProperty = DependencyProperty.Register(nameof(TimeSpanFormat), typeof(TimeSpanFormat), typeof(TimeSpanDisplayItem), new PropertyMetadata(TimeSpanFormat.Days, OnTimeSpanFormatChanged));

		/// <summary>
		/// Text DependencyProperty
		/// </summary>
		public static readonly DependencyProperty TimeSpanProperty = DependencyProperty.Register(nameof(TimeSpan), typeof(TimeSpan?), typeof(TimeSpanDisplayItem), new PropertyMetadata(default(TimeSpan), OnTimeSpanChanged));

		/// <summary>
		/// Gets or sets the Caption
		/// </summary>
		public string Caption
		{
			get { return (string)GetValue(CaptionProperty); }
			set { SetValue(CaptionProperty, value); }
		}

		/// <summary>
		/// Gets or sets the TimeSpanFormat
		/// </summary>
		public TimeSpanFormat TimeSpanFormat
		{
			get { return (TimeSpanFormat)GetValue(TimeSpanFormatProperty); }
			set { SetValue(TimeSpanFormatProperty, value); }
		}

		/// <summary>
		/// Gets or sets the TimeSpan
		/// </summary>
		public TimeSpan? TimeSpan
		{
			get { return (TimeSpan)GetValue(TimeSpanProperty); }
			set { SetValue(TimeSpanProperty, value); }
		}

		#endregion

		#region

		/// <summary>
		/// Called when the Caption Property is changed
		/// </summary>
		/// <param name="dependencyObject">DependencyObject</param>
		/// <param name="dependencyPropertyChangedEventArgs">DependencyPropertyChangedEventArgs</param>
		private static void OnCaptionChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			TimeSpanDisplayItem timeSpanDisplayItem = (TimeSpanDisplayItem)dependencyObject;
			timeSpanDisplayItem.CaptionLabel.Content = dependencyPropertyChangedEventArgs.NewValue as string;
		}

		/// <summary>
		/// Called when the TimeSpanFormat Property is changed
		/// </summary>
		/// <param name="dependencyObject">DependencyObject</param>
		/// <param name="dependencyPropertyChangedEventArgs">DependencyPropertyChangedEventArgs</param>
		private static void OnTimeSpanFormatChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			TimeSpanDisplayItem timeSpanDisplayItem = (TimeSpanDisplayItem)dependencyObject;
			timeSpanDisplayItem.TimeSpan = timeSpanDisplayItem.TimeSpan;
		}

		/// <summary>
		/// Called when the TimeSpan Property is changed
		/// </summary>
		/// <param name="dependencyObject">DependencyObject</param>
		/// <param name="dependencyPropertyChangedEventArgs">DependencyPropertyChangedEventArgs</param>
		private static void OnTimeSpanChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			TimeSpanDisplayItem timeSpanDisplayItem = (TimeSpanDisplayItem)dependencyObject;
			TimeSpan? timeSpan = (TimeSpan?)dependencyPropertyChangedEventArgs.NewValue;
			if (timeSpan != null)
			{
				timeSpanDisplayItem.TimeSpanLabel.Content = TimeSpanExtensions.ToFormatString((TimeSpan)timeSpan, timeSpanDisplayItem.TimeSpanFormat);
			}
			else
			{
				timeSpanDisplayItem.TimeSpanLabel.Content = null;
			}
		}

		#endregion

	}
}
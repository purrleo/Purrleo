//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.DateTime;
using Purrleo.Extensions.Enum;
using System.Windows;
using System.Windows.Controls;
using System;

namespace Purrleo.Core.WPFApp.Presentation.Controls.Display
{
	/// <summary>
	/// Implements logic for the DateTimeDisplayItem
	/// </summary>
	public partial class DateTimeDisplayItem : UserControl
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the DateTimeDisplayItem class
		/// </summary>
		public DateTimeDisplayItem()
		{
			InitializeComponent();
		}

		#endregion

		#region members

		/// <summary>
		/// Caption DependencyProperty
		/// </summary>
		public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(nameof(Caption), typeof(string), typeof(DateTimeDisplayItem), new PropertyMetadata(default(string), OnCaptionChanged));

		/// <summary>
		/// DateTimeFormat DependencyProperty
		/// </summary>
		public static readonly DependencyProperty DateTimeFormatProperty = DependencyProperty.Register(nameof(DateTimeFormat),typeof(DateTimeFormat),typeof(DateTimeDisplayItem),new PropertyMetadata(DateTimeFormat.DateTime, OnDateTimeFormatChanged));

		/// <summary>
		/// Text DependencyProperty
		/// </summary>
		public static readonly DependencyProperty DateTimeProperty = DependencyProperty.Register(nameof(DateTime), typeof(DateTime?), typeof(DateTimeDisplayItem), new PropertyMetadata(default(DateTime), OnDateTimeChanged));

		/// <summary>
		/// Gets or sets the Caption
		/// </summary>
		public string Caption
		{
			get { return (string)GetValue(CaptionProperty); }
			set { SetValue(CaptionProperty, value); }
		}

		/// <summary>
		/// Gets or sets the DateTimeFormat
		/// </summary>
		public DateTimeFormat DateTimeFormat
		{
			get { return (DateTimeFormat)GetValue(DateTimeFormatProperty); }
			set { SetValue(DateTimeFormatProperty, value); }
		}

		/// <summary>
		/// Gets or sets the DateTime
		/// </summary>
		public DateTime? DateTime
		{
			get { return (DateTime)GetValue(DateTimeProperty); }
			set { SetValue(DateTimeProperty, value); }
		}

		#endregion

		#region methods

		/// <summary>
		/// Called when the Caption Property is changed
		/// </summary>
		/// <param name="dependencyObject">DependencyObject</param>
		/// <param name="dependencyPropertyChangedEventArgs">DependencyPropertyChangedEventArgs</param>
		private static void OnCaptionChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			DateTimeDisplayItem dateTimeDisplayItem = (DateTimeDisplayItem)dependencyObject;
			dateTimeDisplayItem.CaptionLabel.Content = dependencyPropertyChangedEventArgs.NewValue as string;
		}

		/// <summary>
		/// Called when the DateTimeFormat Property is changed
		/// </summary>
		/// <param name="dependencyObject">DependencyObject</param>
		/// <param name="dependencyPropertyChangedEventArgs">DependencyPropertyChangedEventArgs</param>
		private static void OnDateTimeFormatChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			DateTimeDisplayItem dateTimeDisplayItem = (DateTimeDisplayItem)dependencyObject;
			dateTimeDisplayItem.DateTime = dateTimeDisplayItem.DateTime;
		}

		/// <summary>
		/// Called when the DateTime Property is changed
		/// </summary>
		/// <param name="dependencyObject">DependencyObject</param>
		/// <param name="dependencyPropertyChangedEventArgs">DependencyPropertyChangedEventArgs</param>
		private static void OnDateTimeChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			DateTimeDisplayItem dateTimeDisplayItem = (DateTimeDisplayItem)dependencyObject;
			dateTimeDisplayItem.DateTimeLabel.Content = ((DateTime?)dependencyPropertyChangedEventArgs.NewValue)?.ToString(dateTimeDisplayItem.DateTimeFormat.ToStringValue());
		}

		#endregion

	}
}

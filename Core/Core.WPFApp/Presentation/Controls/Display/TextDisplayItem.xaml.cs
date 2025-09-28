//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Windows;
using System.Windows.Controls;

namespace Purrleo.Core.WPFApp.Presentation.Controls.Display
{
	/// <summary>
	/// Implements logic for the TextDataItem
	/// </summary>
	public partial class TextDisplayItem : UserControl
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the TextDisplayItem
		/// </summary>
		public TextDisplayItem()
		{
			InitializeComponent();
		}

		#endregion

		#region members

		/// <summary>
		/// Caption DependencyProperty
		/// </summary>
		public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(nameof(Caption), typeof(string), typeof(TextDisplayItem), new PropertyMetadata(default(string), OnCaptionChanged));

		/// <summary>
		/// Text DependencyProperty
		/// </summary>
		public static readonly DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text), typeof(string), typeof(TextDisplayItem), new PropertyMetadata(default(string), OnTextChanged));

		/// <summary>
		/// Gets or sets the Caption
		/// </summary>
		public string Caption
		{
			get { return (string)GetValue(CaptionProperty); }
			set { SetValue(CaptionProperty, value); }
		}

		/// <summary>
		/// Gets or sets the Text
		/// </summary>
		public string Text
		{
			get { return (string)GetValue(TextProperty); }
			set { SetValue(TextProperty, value); }
		}

		#endregion

		#region binding methods

		/// <summary>
		/// Called when the Caption Property is changed
		/// </summary>
		/// <param name="dependencyObject">DependencyObject</param>
		/// <param name="dependencyPropertyChangedEventArgs">DependencyPropertyChangedEventArgs</param>
		private static void OnCaptionChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			TextDisplayItem control = (TextDisplayItem)dependencyObject;
			control.CaptionLabel.Content = dependencyPropertyChangedEventArgs.NewValue as string;
		}

		/// <summary>
		/// Called when the Text Property is changed
		/// </summary>
		/// <param name="dependencyObject">DependencyObject</param>
		/// <param name="dependencyPropertyChangedEventArgs">DependencyPropertyChangedEventArgs</param>
		private static void OnTextChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			TextDisplayItem control = (TextDisplayItem)dependencyObject;
			control.TextLabel.Content = dependencyPropertyChangedEventArgs.NewValue as string;
		}

		#endregion


	}
}

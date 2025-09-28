//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Tools.WF.FileExplorer.Controls;
using Purrleo.Tools.WF.FileExplorer.Models;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;

namespace Purrleo.Tools.WF.FileExplorer.Prompts
{
	/// <summary>
	/// Implements web request prompt functionality.
	/// </summary>
	public partial class WebRequestPrompt : Form
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the IFileEditor class.
		/// </summary>
		/// <param name="fileEditor">IFileEditor to start a webrequest with.</param>
		public WebRequestPrompt(IFileEditor? fileEditor)
		{
			InitializeComponent();
			if (!DesignMode)
			{
				InitializeDataBindings();
			}
			if (fileEditor != null)
			{
				Path = fileEditor.FileViewModel.Path;
			}
		}

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the Headers.
		/// </summary>
		public string? ContentType { get; set; }

		/// <summary>
		/// Gets or sets the Url.
		/// </summary>
		public string? Url { get; set; }

		/// <summary>
		/// Gets or sets the Path.
		/// </summary>
		public string? Path { get; set; }

		/// <summary>
		/// Gets or sets the ResponseBody.
		/// </summary>
		private byte[]? ResponseBody { get; set; }

		/// <summary>
		/// Gets or sets the WebRequestType.
		/// </summary>
		private WebRequestType WebRequestType { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Cancel the action and close the prompt.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void CancelActionButtonClicked(object? sender, EventArgs e)
		{
			Close();
		}

		/// <summary>
		/// Start a http-get request.
		/// </summary>
		/// <param name="httpClient">HttpClient</param>
		private async Task GetAsync(HttpClient httpClient)
		{
			try
			{
				using (HttpClient client = new HttpClient())
				{
					HttpResponseMessage response = await client.GetAsync(Url);
					response.EnsureSuccessStatusCode();
					OutputRichTextBox.AppendText($"Headers='{response.Headers.ToString()}'\n");
					ResponseBody = await response.Content.ReadAsByteArrayAsync();
					SaveActionButton.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				OutputRichTextBox.AppendText($"Error='{ex.Message}'\n");
				RequestActionButton.Enabled = true;
				return;
			}
			OutputRichTextBox.AppendText($"Request successfull!\n");
			RequestActionButton.Enabled = true;
		}

		/// <summary>
		/// Initialize the bindable control properties.
		/// </summary>
		private void InitializeDataBindings()
		{
			RequestTypeComboBox.DataSource = Enum.GetValues(typeof(WebRequestType));
			RequestUrlTextBox.DataBindings.Add("Text", this, "Url", true, DataSourceUpdateMode.OnPropertyChanged);
			RequestContentTypeTextBox.DataBindings.Add("Text", this, "ContentType", true, DataSourceUpdateMode.OnPropertyChanged);
			RequestBodyPathTextBox.DataBindings.Add("Text", this, "Path", true, DataSourceUpdateMode.OnPropertyChanged);
		}

		/// <summary>
		/// Start a http-post request.
		/// </summary>
		/// <param name="httpClient">HttpClient</param>
		/// <param name="body">Request Body</param>
		private async Task PostAsync(HttpClient httpClient, byte[] body)
		{
			try
			{
				using (HttpClient client = new HttpClient())
				{
					using (ByteArrayContent byteContent = new ByteArrayContent(body))
					{
						byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(ContentType);
						byteContent.Headers.ContentLength = body.Length;
						HttpResponseMessage response = await client.PostAsync(Url, byteContent);
						response.EnsureSuccessStatusCode();
						OutputRichTextBox.AppendText($"Headers='{response.Headers.ToString()}'\n");
						ResponseBody = await response.Content.ReadAsByteArrayAsync();
						SaveActionButton.Enabled = true;
					}
				}
			}
			catch (Exception ex)
			{
				OutputRichTextBox.AppendText($"Error='{ex.Message}'\n");
				RequestActionButton.Enabled = true;
				return;
			}
			OutputRichTextBox.AppendText($"Request successfull!\n");
			RequestActionButton.Enabled = true;
		}

		/// <summary>
		/// Start the WebRequest.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void RequestActionButtonClicked(object? sender, EventArgs e)
		{
			try
			{
				SaveActionButton.Enabled = false;
				RequestActionButton.Enabled = false;
				HttpClient httpClient = new HttpClient();
				OutputRichTextBox.AppendText($"Starting request...\n");
				switch (WebRequestType)
				{
					case WebRequestType.Post:
						byte[] body = File.ReadAllBytes(Path!);
						_ = PostAsync(httpClient, body);
						break;
					case WebRequestType.Get:
						_ = GetAsync(httpClient);
						break;
				}
			}
			catch (Exception ex)
			{
				OutputRichTextBox.AppendText($"Error='{ex.Message}'\n");
				MessageBox.Show($"File '{Path}' could not be loaded!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void RequestTypeChanged(object? sender, EventArgs e)
		{
			WebRequestType = (WebRequestType)RequestTypeComboBox.SelectedItem!;
		}

		/// <summary>
		/// Save the response message.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void SaveActionButtonClicked(object? sender, EventArgs e)
		{
			if (ResponseSaveFileDialog.ShowDialog() == DialogResult.OK)
			{
				string filePath = ResponseSaveFileDialog.FileName;
				try
				{
					File.WriteAllBytes(filePath, ResponseBody);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Faile to save file! {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		#endregion

	}
}

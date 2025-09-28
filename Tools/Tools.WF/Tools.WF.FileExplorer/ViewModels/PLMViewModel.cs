//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Files.Message;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System;
using ContentType = Purrleo.Files.Message.FileHandler.ContentType;

namespace Purrleo.Tools.WF.FileExplorer.ViewModels
{
	/// <summary>
	/// Implements Purrleo Message viewmodel functionality.
	/// </summary>
	public class PLMViewModel : FileViewModel
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the PLMViewModel class.
		/// </summary>
		public PLMViewModel() : base(true)
		{
			PLM = FileHandler.FromData(ContentType.RAW);
		}

		/// <summary>
		/// Initializes a new instance of the PLMViewModel class.
		/// </summary>
		/// <param name="path">Path</param>
		public PLMViewModel(string path) : base(false)
		{
			Path = path;
			PLM = FileHandler.FromPath(path);
		}

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the Content.
		/// </summary>
		public string Content
		{
			get
			{
				switch (FileType)
				{
					case ContentType.RAW:
						return Convert.ToBase64String(RawContent.ToArray());
					case ContentType.JSON:
						return StringContent;
					case ContentType.XML:
						return StringContent;
					default: throw new NotImplementedException();
				}
			}
			set
			{
				switch (FileType)
				{
					case ContentType.JSON:
						StringContent = value;
						break;
					case ContentType.XML:
						StringContent = value;
						break;
					default: throw new NotImplementedException();
				}
			}
		}

		/// <summary>
		/// Gets the ContentReadOnly.
		/// </summary>
		public bool ContentReadOnly
		{
			get
			{
				return FileType == ContentType.RAW;
			}
		}

		/// <summary>
		/// Gets or sets the Created.
		/// </summary>
		public DateTime? Created
		{
			get
			{
				return PLM.Created;
			}
			set
			{
				PLM.Created = value;
				Changed = true;
				OnPropertyChangedForAll();
			}
		}

		/// <summary>
		/// Gets or sets the FileType.
		/// </summary>
		public ContentType? FileType
		{
			get
			{
				return PLM.FType;
			}
			set
			{
				PLM.FType = value ?? ContentType.RAW;
				Changed = true;
				OnPropertyChangedForAll();
			}
		}

		/// <summary>
		/// Gets or sets the Header.
		/// </summary>
		public JObject Header
		{
			get
			{
				return PLM.Header;
			}
			set
			{
				PLM.Header = value;
				Changed = true;
				OnPropertyChangedForAll();
			}
		}

		/// <summary>
		/// Gets or sets the PLM.
		/// </summary>
		public FileHandler PLM { get; set; }

		/// <summary>
		/// Gets or sets the RawContent.
		/// </summary>
		public IEnumerable<byte> RawContent
		{
			get
			{
				return PLM.Content;
			}
			set
			{
				PLM.Content = value;
				Changed = true;
				OnPropertyChangedForAll();
			}
		}

		/// <summary>
		/// Gets or sets the StringContent.
		/// </summary>
		public string StringContent
		{
			get
			{
				return PLM.ToString();
			}
			set
			{
				PLM.Content = Encoding.UTF8.GetBytes(value);
				Changed = true;
				OnPropertyChangedForAll();
			}
		}

		#endregion

	}
}
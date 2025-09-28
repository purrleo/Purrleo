//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.DateTime;
using Purrleo.Extensions.JObject;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System;

namespace Purrleo.Files.Message
{
	/// <summary>
	/// Implements functionality to handle the purrleo message file type.
	/// </summary>
	public sealed partial class FileHandler
	{

		#region constants

		/// <summary>
		/// File extenstion
		/// </summary>
		private const string _extension = ".plm";

		/// <summary>
		/// Bytes reserved at the start of the file representing the length of the header.
		/// </summary>
		private const int _headerInfoLength = 2;

		/// <summary>
		/// Http content-type
		/// </summary>
		private const string _httpContentType = "application/plm";

		#endregion

		#region constructor

		/// <summary>
		/// Initializes a new instance of the FileHandler class.
		/// </summary>
		/// <param name="raw">The actual raw file content</param>
		public FileHandler(IEnumerable<byte> raw)
		{
			Raw = raw;
		}

		#endregion

		#region members

		/// <summary>
		/// The actual raw bytes of the file.
		/// </summary>
		public IEnumerable<byte> Raw { get; set; }

		/// <summary>
		/// The header of the file in json representation.
		/// </summary>
		public JObject Header
		{
			get
			{
				var test = Encoding.UTF8.GetString(Raw.Skip(_headerInfoLength).Take(HeaderLength).ToArray());
				return JObject.Parse(test);
			}
			set => Raw = Encode(value, Content);
		}

		/// <summary>
		/// The length of the header.
		/// </summary>
		public short HeaderLength
		{
			get
			{
				return BitConverter.ToInt16(Raw.Take(_headerInfoLength).ToArray(), 0);
			}
		}
		
		/// <summary>
		/// The type of content wrapped by the file.
		/// </summary>
		public ContentType FType
		{
			get
			{
				string? typeString = (string?)Header.GetEnum(HeaderKey.Type);
				if (typeString != null)
				{
					return EnumExtensions.FromStringValue<ContentType>(typeString);
				}
				return ContentType.RAW;
			}
			set
			{
				var header = Header;
				header.SetEnum(HeaderKey.Type, value.ToStringValue());
				Raw = Encode(header, Content);
			}
		}

		/// <summary>
		/// The DateTime the file has been created.
		/// </summary>
		public DateTime? Created
		{
			get
			{
				string? createdString = Header.GetEnum<DateTime?, HeaderKey>(HeaderKey.Created)?.ToFormatString();
				if (createdString != null)
				{
					return DateTimeExtensions.FromFormatString(createdString);
				}
				return null;
			}
			set
			{
				var header = Header;
				header.SetEnum(HeaderKey.Type, value);
				Raw = Encode(header, Content);
			}
		}

		/// <summary>
		/// Gets or sets a value from the header json.
		/// </summary>
		/// <param name="propertyName">Value key</param>
		public JToken? this[string propertyName]
		{
			get
			{
				return Header[propertyName];
			}
			set
			{
				var header = Header;
				header[propertyName] = value;
				Raw = Encode(header, Content);
			}
		}

		/// <summary>
		/// Gets or sets a value from the header json.
		/// </summary>
		/// <param name="headerEnum">Header Enumeration</param>
		public JToken? this[Enum headerEnum]
		{
			get
			{
				return Header.GetEnum(headerEnum);
			}
			set
			{
				var header = Header;
				header.SetEnum(headerEnum, value);
				Raw = Encode(header, Content);
			}
		}

		/// <summary>
		/// The wrapped raw content of the file.
		/// </summary>
		public IEnumerable<byte> Content
		{
			get => Raw.Skip(_headerInfoLength + HeaderLength);
			set => Raw = Encode(Header, value);
		}

		#endregion

		#region methods

		/// <summary>
		/// Encode a header and content to a raw byte representation.
		/// </summary>
		/// <param name="header">The header to encode.</param>
		/// <param name="content">The content to encode.</param>
		/// <returns>The encoded byte representation</returns>
		private static byte[] Encode(JObject header, IEnumerable<byte> content)
		{
			byte[] headerRaw = Encoding.UTF8.GetBytes(header.ToString());
			var file = new List<byte>();
			file.AddRange(BitConverter.GetBytes((short)headerRaw.Length));
			file.AddRange(headerRaw);
			file.AddRange(content);
			return file.ToArray();
		}

		/// <summary>
		/// Create a <see cref="FileHandler"/> from given data.
		/// </summary>
		/// <param name="fType">The type of content wrapped by the file.</param>
		/// <param name="created">The datetime the file has been created.</param>
		/// <param name="content">The wrapped raw content of the file.</param>
		/// <returns>Initialized FileHandler</returns>
		public static FileHandler FromData(ContentType fType, DateTime created, IEnumerable<byte>? content = null)
		{
			var header = new JObject();
			header.SetEnum(HeaderKey.Type, fType.ToStringValue());
			header.SetEnum(HeaderKey.Created, created.ToFormatString());
			return new FileHandler(Encode(header, content ?? new byte[0]));
		}

		/// <summary>
		/// Create a <see cref="FileHandler"/> from given data with now as created datetime.
		/// </summary>
		/// <param name="fType">The type of content wrapped by the file.</param>
		/// <param name="content">The wrapped raw content of the file.</param>
		/// <returns>Initialized FileHandler</returns>
		public static FileHandler FromData(ContentType fType, IEnumerable<byte>? content = null)
		{
			return FromData(fType, DateTime.Now, content);
		}

		/// <summary>
		/// Create a <see cref="FileHandler"/> from given string.
		/// </summary>
		/// <param name="fType">The type of content wrapped by the file.</param>
		/// <param name="created">The datetime the file has been created.</param>
		/// <param name="content">The wrapped string content of the file.</param>
		/// <returns>Initialized FileHandler</returns>
		public static FileHandler FromData(ContentType fType, DateTime created, string content)
		{
			return FromData(fType, created, Encoding.UTF8.GetBytes(content));
		}

		/// <summary>
		/// Create a <see cref="FileHandler"/> from given string with now as created datetime.
		/// </summary>
		/// <param name="fType">The type of content wrapped by the file.</param>
		/// <param name="content">The wrapped string content of the file.</param>
		/// <returns>Initialized FileHandler</returns>
		public static FileHandler FromData(ContentType fType, string content)
		{
			return FromData(fType, DateTime.Now, Encoding.UTF8.GetBytes(content));
		}

		/// <summary>
		/// Creates a <see cref="FileHandler"/> from a <see cref="JObject"/>.
		/// </summary>
		/// <param name="created">The datetime the file has been created.</param>
		/// <param name="content">The wrapped json content of the file.</param>
		/// <returns>Initialized FileHandler</returns>
		public static FileHandler FromJson(DateTime created, JObject content)
		{
			return FromData(ContentType.JSON, created, Encoding.UTF8.GetBytes(content.ToString()));
		}

		/// <summary>
		/// Creates a <see cref="FileHandler"/> from a <see cref="JObject"/> with now as created datetime.
		/// </summary>
		/// <param name="content">The wrapped json content of the file.</param>
		/// <returns>Initialized FileHandler</returns>
		public static FileHandler FromJson(JObject content)
		{
			return FromJson(DateTime.Now, content);
		}

		/// <summary>
		/// Load a file from a given path.
		/// </summary>
		/// <param name="directory">The directory</param>
		/// <param name="file">The name excluding the extension</param>
		/// <returns>Initialized FileHandler</returns>
		public static FileHandler FromPath(string directory, string file)
		{
			return new FileHandler(File.ReadAllBytes($"{directory}\\{file}{_extension}"));
		}

		/// <summary>
		/// Load a file from a given path.
		/// </summary>
		/// <param name="path">Path to the File</param>
		/// <returns>Initialized FileHandler</returns>
		public static FileHandler FromPath(string path)
		{
			return new FileHandler(File.ReadAllBytes(path));
		}

		/// <summary>
		/// Create a FHandler from given data.
		/// </summary>
		/// <param name="fType">The type of content wrapped by the file.</param>
		/// <param name="created">The datetime the file has been created.</param>
		/// <param name="content">The wrapped string content of the file.</param>
		/// <returns>Initialized FileHandler</returns>
		public static FileHandler FromString(ContentType fType, DateTime created, string content)
		{
			return FromData(fType, created, Encoding.UTF8.GetBytes(content));
		}

		/// <summary>
		/// Save the file to a given location.
		/// </summary>
		/// <param name="directory">The directory</param>
		/// <param name="file">The name excluding the extension</param>
		public void Save(string directory, string file)
		{
			File.WriteAllBytes($"{directory}\\{file}{_extension}", Raw.ToArray());
		}

		/// <summary>
		/// Returns the Filehandler as an ASP-Net Controller Response.
		/// </summary>
		/// <returns>Controller Response</returns>
		public IActionResult ToHttpResponse(Controller controller)
		{
			return controller.File(Raw.ToArray(), _httpContentType);
		}

		/// <summary>
		/// Return the content parsed to json object.
		/// </summary>
		/// <returns>JObject</returns>
		public JObject ToJson()
		{
			return JObject.Parse(ToString());
		}

		/// <summary>
		/// Return the content parsed to a string.
		/// </summary>
		/// <returns>Content string</returns>
		public override string ToString()
		{
			return Encoding.UTF8.GetString(Content.ToArray());
		}

		/// <summary>
		/// Validates a header json.
		/// </summary>
		/// <param name="header">Header to validate</param>
		/// <returns>Validation State</returns>
		public static bool ValidateHeader(JObject header)
		{
			try
			{
				string? typeString = (string?)header.GetEnum(HeaderKey.Type);
				string? createdString = header.GetEnum<DateTime?, HeaderKey>(HeaderKey.Created)?.ToFormatString();
				if (typeString == null || createdString == null)
				{
					return false;
				}
				ContentType ContentType = EnumExtensions.FromStringValue<ContentType>(typeString);
				DateTime created = DateTimeExtensions.FromFormatString(createdString);
			}
			catch
			{
				return false;
			}
			return true;
		}

		#endregion

	}
}
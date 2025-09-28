//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp.Views;
using Purrleo.Core.WPFApp.Models;
using Purrleo.Core.WPFApp;
using Purrleo.Extensions.DateTime;
using Purrleo.Extensions.Enum;
using Purrleo.Web.Manager.Models;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System;

namespace Purrleo.Web.Manager.Repositories
{
	/// <summary>
	/// Declares serialization logic for the <see cref="InstanceProfile"/> class.
	/// </summary>
	public static class InstanceProfileRepository
	{

		#region xml-serialization

		/// <summary>
		/// Parses an <see cref="XmlElement"/> to the <see cref="InstanceProfile">Data Model</see>.
		/// </summary>
		public static InstanceProfile FromXmlNode(XmlElement element)
		{
			InstanceProfile profile = new InstanceProfile();
			if (!element.HasAttribute("Name"))
			{
				throw new Exception("Invalid XML-Data: InstanceProfile does not have the name attribute!");
			}
			profile.Name = element.GetAttribute("Name");
			try
			{
				profile.LmDate = DateTimeExtensions.FromFormatString(element["LmDate"]!.InnerText);
				profile.Desc = element["Desc"]!.InnerText ?? string.Empty;
				XmlElement typesNode = element["InstanceTypes"]!;
				if (typesNode != null)
				{
					profile.InstanceTypes = new List<InstanceType>();
					foreach (XmlElement typeNode in typesNode.GetElementsByTagName("InstanceType"))
					{
						profile.InstanceTypes.Add(EnumExtensions.FromStringValue<InstanceType>(typeNode.InnerText));
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Invalid XML-Data: {ex.ToString()}");
			}
			return profile;
		}

		/// <summary>
		/// Reads the InstanceProfile file.
		/// </summary>
		public static IEnumerable<InstanceProfile> ReadXmlFile()
		{
			XmlDocument document = new XmlDocument();
			List<InstanceProfile> profiles = new List<InstanceProfile>();
			try
			{
				document.Load(Application.WebManagerObject.InstanceProfilesFilePath);
			}
			catch (FileNotFoundException)
			{
				return profiles;
			}
			catch (DirectoryNotFoundException)
			{
				return profiles;
			}
			catch (Exception ex)
			{
				WPFApp.DisplayMessage(MessageType.Warning, WPFApp.GetResourceText("WarningMessage.Title"), ex.ToString());
				return profiles;
			}
			XmlNodeList? profileNodes = document.SelectNodes("/InstanceProfiles/InstanceProfile");
			if (profileNodes != null)
			{
				try
				{
					foreach (XmlElement profileNode in profileNodes)
					{
						profiles.Add(FromXmlNode(profileNode));
					}
				}
				catch (Exception ex)
				{
					WPFApp.DisplayMessage(MessageType.Warning, WPFApp.GetResourceText("WarningMessage.Title"), ex.ToString());
					profiles.Clear();
				}
			}
			return profiles;
		}

		/// <summary>
		/// Parses a <see cref="InstanceProfile">Data Model</see> to an <see cref="XmlElement"/>.
		/// </summary>
		public static XmlElement ToXmlNode(XmlDocument doc, InstanceProfile profile)
		{
			XmlElement root = doc.CreateElement("InstanceProfile");
			XmlAttribute nameAttr = doc.CreateAttribute("Name");
			nameAttr.Value = profile.Name;
			root.Attributes.Append(nameAttr);
			XmlElement lmDateNode = doc.CreateElement("LmDate");
			lmDateNode.InnerText = profile.LmDate.ToFormatString();
			root.AppendChild(lmDateNode);
			XmlElement descNode = doc.CreateElement("Desc");
			descNode.InnerText = profile.Desc ?? string.Empty;
			XmlElement typesNode = doc.CreateElement("InstanceTypes");
			foreach (InstanceType type in profile.InstanceTypes)
			{
				XmlElement typeNode = doc.CreateElement("InstanceType");
				typeNode.InnerText = type.ToStringValue();
				typesNode.AppendChild(typeNode);
			}
			root.AppendChild(typesNode);
			return root;
		}

		/// <summary>
		/// Writes the instance profile file.
		/// </summary>
		public static void WriteXmlFile(IEnumerable<InstanceProfile> profiles)
		{
			XmlDocument document = new XmlDocument();
			XmlElement root = document.CreateElement("InstanceProfiles");
			foreach (InstanceProfile profile in profiles)
			{
				root.AppendChild(ToXmlNode(document, profile));
			}
		}

		#endregion

	}
}